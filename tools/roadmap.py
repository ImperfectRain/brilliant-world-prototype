"""Inspect and validate the versioned Brilliant World dependency graph."""

import argparse
from graphlib import CycleError, TopologicalSorter
import json
from pathlib import Path
import re
import sys

ROADMAP = Path(__file__).resolve().parents[1] / "Docs" / "roadmap"
ID_PATTERN = re.compile(r"BW[a-z]+-[0-9]{4}")
FILE_PATTERN = re.compile(r"BW[a-z]+")
ACTIVE = {"planned", "in_progress", "done"}
RETIRED = {"superseded", "cancelled"}
TEXT_FIELDS = ("id", "title", "status", "scope", "out_of_scope", "acceptance")
LIST_FIELDS = ("depends_on", "sources", "evidence", "external_blockers", "replaced_by")


def strings(value):
    return isinstance(value, list) and all(isinstance(item, str) and item.strip() for item in value)


def load_tasks(directory=ROADMAP):
    tasks = {}
    errors = []
    for file in sorted(directory.glob("*.json")):
        if not FILE_PATTERN.fullmatch(file.stem):
            errors.append(f"{file.name}: expected a workstream file such as BWa.json")
            continue
        try:
            rows = json.loads(file.read_text(encoding="utf-8"))
        except (OSError, UnicodeError, ValueError) as error:
            errors.append(f"{file.name}: {error}")
            continue
        if not isinstance(rows, list) or not rows:
            errors.append(f"{file.name}: expected a non-empty task list")
            continue
        for line, task in enumerate(rows, 1):
            label = f"{file.name} task {line}"
            if not isinstance(task, dict):
                errors.append(f"{label}: expected a task object")
                continue
            invalid = [key for key in TEXT_FIELDS if not isinstance(task.get(key), str) or not task[key].strip()]
            invalid += [key for key in LIST_FIELDS if not strings(task.get(key, []))]
            invalid += [key for key in ("depends_on", "sources") if key not in task]
            unknown = task.keys() - set(TEXT_FIELDS) - set(LIST_FIELDS) - {"legacy"}
            if invalid or unknown:
                errors.append(f"{label}: invalid or missing fields {invalid}; unknown fields {sorted(unknown)}")
                continue
            task_id = task["id"]
            if not ID_PATTERN.fullmatch(task_id) or task_id.split("-")[0] != file.stem:
                errors.append(f"{label}: {task_id} does not match its workstream")
                continue
            if task_id in tasks:
                errors.append(f"{label}: duplicate ID {task_id}")
                continue
            tasks[task_id] = task
            if task["status"] not in ACTIVE | RETIRED:
                errors.append(f"{task_id}: unknown status {task['status']}")
            if not task["sources"]:
                errors.append(f"{task_id}: at least one design source is required")
            for source in task["sources"]:
                if not (file.parent / source.split("#", 1)[0]).is_file():
                    errors.append(f"{task_id}: missing design source {source}")
            if "legacy" in task and (not isinstance(task["legacy"], str) or not task["legacy"].strip()):
                errors.append(f"{task_id}: legacy reference must be non-empty text")
            for key in ("depends_on", "replaced_by"):
                if len(set(task.get(key, []))) != len(task.get(key, [])):
                    errors.append(f"{task_id}: repeated entries in {key}")

    if not tasks:
        errors.append("No roadmap tasks found.")
    for task_id, task in tasks.items():
        for dependency in task["depends_on"]:
            if dependency not in tasks:
                errors.append(f"{task_id}: unknown prerequisite {dependency}")
            elif task["status"] in ACTIVE and tasks[dependency]["status"] in RETIRED:
                errors.append(f"{task_id}: prerequisite {dependency} is retired; update the dependency")
        replacements = task.get("replaced_by", [])
        if (task["status"] == "superseded") != bool(replacements):
            errors.append(f"{task_id}: superseded status requires replacement IDs and vice versa")
        for replacement in replacements:
            if replacement not in tasks or replacement == task_id:
                errors.append(f"{task_id}: invalid replacement {replacement}")
        if task["status"] in {"in_progress", "done"} and blockers(task, tasks):
            errors.append(f"{task_id}: {task['status']} task has open blockers")
        if task["status"] in RETIRED | {"done"} and not task.get("evidence"):
            errors.append(f"{task_id}: completed or retired task needs evidence or a decision reference")

    for field in ("depends_on", "replaced_by"):
        graph = {task_id: task.get(field, []) for task_id, task in tasks.items()}
        try:
            TopologicalSorter(graph).prepare()
        except CycleError as error:
            errors.append(f"{field} cycle: {' -> '.join(error.args[1])}")
    if errors:
        raise ValueError("\n".join(errors))
    return tasks


def blockers(task, tasks):
    pending = [dep for dep in task["depends_on"] if tasks.get(dep, {}).get("status") != "done"]
    return pending + task.get("external_blockers", [])


def render_task(task, tasks):
    print(f"{task['id']}  {task['title']} ({task['status']})")
    print(f"Scope: {task['scope']}")
    print(f"Out of scope: {task['out_of_scope']}")
    print(f"Acceptance: {task['acceptance']}")
    for dep in task["depends_on"]:
        print(f"Prerequisite: {dep} ({tasks[dep]['status']}) — {tasks[dep]['title']}")
    print(f"Open blockers: {', '.join(blockers(task, tasks)) or 'none'}")
    downstream = [key for key, row in sorted(tasks.items()) if task["id"] in row["depends_on"]]
    print(f"Required by: {', '.join(downstream) or 'none'}")
    print(f"Sources: {', '.join(task['sources'])}")
    for item in task.get("evidence", []):
        print(f"Evidence: {item}")
    if task.get("replaced_by"):
        print(f"Replaced by: {', '.join(task['replaced_by'])}")


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    commands = parser.add_subparsers(dest="command", required=True)
    commands.add_parser("check", help="validate IDs, sources, statuses and dependency graph")
    commands.add_parser("ready", help="list planned tasks with no open blockers")
    show = commands.add_parser("show", help="inspect one task and its direct dependencies")
    show.add_argument("id")
    args = parser.parse_args()
    try:
        tasks = load_tasks()
    except ValueError as error:
        print(error, file=sys.stderr)
        return 1
    if args.command == "check":
        print(f"Roadmap valid ({len(tasks)} tasks).")
    elif args.command == "ready":
        for task_id, task in sorted(tasks.items()):
            if task["status"] == "planned" and not blockers(task, tasks):
                print(f"{task_id}  {task['title']}")
    else:
        if args.id not in tasks:
            parser.error(f"unknown roadmap ID {args.id}")
        render_task(tasks[args.id], tasks)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
