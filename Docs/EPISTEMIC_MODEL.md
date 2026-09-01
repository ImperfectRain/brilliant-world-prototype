# Epistemic Model

## Purpose

## Document Role and Connections

**Status:** Canonical unless marked provisional.  
**Role:** Canonical model of truth, observation, memory, claims, belief, evidence, rumor, deduction, and institutional knowledge.

**Owns:** epistemic state transitions and provenance.

**Depends on:** `SIMULATION_ONTOLOGY.md`, `ACTION_SYSTEM.md`, `SIMULATION_LOD.md`.

**Feeds:** `KNOWLEDGE_UI.md`, NPC goals, crime/authority, economic knowledge, narrative situations, dialogue.

**Navigation rule:** This file owns the subjects above. Other documents may summarize them, but implementation details should link back here rather than fork a second definition. See `PROJECT_DOCUMENT_MAP.md` for the full dependency graph.


Specify how truth becomes observation, memory, claim, belief, rumor,
evidence, and institutional action.

This is the defining differentiator of the project.

## Core Separation

``` text
WORLD TRUTH
    ↓ observability
OBSERVATION
    ↓ retention/interpretation
MEMORY / BELIEF
    ↓ communication intent
CLAIM
    ↓ recipient interpretation
RECIPIENT BELIEF
    ↓ action
NEW WORLD EVENT
```

No step is automatically equivalent to another.

## 1. World Truth

Authoritative events record what physically/socially occurred.

Example:

``` text
Event #4812
Type: ItemTransfer
Actor: Nera
Item: Silver Brooch #92
From: Mara's cabinet
To: Nera
Time: 21:14
Location: Mara's house
Method: Take
```

This does not automatically create knowledge.

## 2. Observability

An event declares observable features/channels.

Potential channels: - visual; - auditory; - tactile; - magical; -
documentary; - social; - inferred environmental trace.

Each potential observer is evaluated against: - position; - occlusion; -
attention; - Perception; - relevant skill; - environmental conditions; -
concealment; - event salience.

Output is an Observation with limited precision.

Example:

``` text
Observer: Toma
Observed:
  person-shaped figure near cabinet
  cabinet opened
  metallic object handled
Identity confidence: low
```

## 3. Memory and Interpretation

Observations can produce memories and propositions.

Interpretation may depend on: - knowledge; - prior beliefs; - skill; -
culture; - emotional state; - relationship; - expectations.

Toma may infer:

``` text
Someone took something from Mara's cabinet.
```

without knowing who or what.

Do not overbuild biologically realistic memory decay initially. Start
with stable memories plus explicit uncertainty. Add distortion only when
it creates decisions.

## 4. Claims

Speech communicates claims, not raw memory objects.

An actor chooses: - topic; - proposition; - intent; - audience; - degree
of disclosure; - truthfulness; - framing.

Example truthful claim:

``` text
"I saw someone at Mara's cabinet."
```

Example instrumental distortion:

``` text
"I think Daro was stealing from Mara."
```

The second claim can exist even if the speaker never observed Daro.

Record: - speaker; - intended audience; - proposition; - asserted
confidence; - source references; - intent; - timestamp.

## 5. Belief Update

Recipients evaluate claims/evidence using structured factors.

Candidate inputs: - source trust; - source expertise; - relationship; -
consistency with prior beliefs; - corroboration; - evidence strength; -
cultural/institutional authority; - self-interest; -
prejudice/grievance; - recency; - directness of source.

Do not reduce the entire process to one hidden credibility roll.
Preserve supporting/contradicting reasons.

Example:

``` text
Belief: Daro stole Mara's brooch
Confidence: 0.64
Supports:
  Nera claimed she saw him
  Daro has prior theft rumor
Contradicts:
  Daro was reportedly at tavern
```

## 6. Rumor Propagation

Rumor is repeated Claim creation.

A recipient can: - repeat accurately; - summarize; - omit uncertainty; -
exaggerate; - substitute a target; - weaponize; - deny; - refuse to
spread.

Propagation probability depends on: - salience; - relationship; -
personality; - social norm; - risk; - audience; - relevance; - novelty.

Information channels impose different behavior: - tavern gossip:
fast/noisy; - notice board: slower/institutionally filtered; - guild
record: specialized; - merchant network: commercially biased; -
traveler: geographically mobile; - official report: high institutional
weight, not guaranteed truth.

## 7. Evidence

Evidence influences beliefs but requires interpretation.

Examples: - stolen brooch in someone's possession; - broken lock; -
witness statement; - ledger entry; - blood; - footprints; - absence from
expected location; - item provenance; - magical residue.

Evidence can be: - planted; - destroyed; - hidden; - misunderstood; -
forged; - authentic but misleading.

The authoritative system knows the provenance of evidence. Actors know
only what they can establish.

## 8. Deduction

Open design question: exact balance of player reasoning vs character
reasoning.

Current recommended hybrid: - raw known facts are always available; -
the human player may notice any connection themselves; - sufficient
relevant character capability automatically surfaces structured
deductions, contradictions, or possible leads; - deductions are
propositions with confidence, not new world truth.

Example: Known: - caravan departed Monday; - normal journey two days; -
bridge damaged Tuesday; - traveler saw caravan eastbound Monday; -
western gate has no recollection.

High Investigation may create:

``` text
Deduction:
The caravan may have been near the eastern bridge when the storm arrived.
Confidence: moderate
DerivedFrom: [facts...]
```

A low-Investigation character can still act on the same human player's
insight if the action itself is physically/socially available.

## 9. Lying

Lying is an intentional Claim action.

Possible lie forms: - false proposition; - false certainty; -
omission; - substituted subject; - fabricated source; - misleading
implication.

A liar requires: - motive/goal; - awareness sufficient to construct the
lie; - selected audience.

A lie does not alter world truth.

## 10. Contradiction

The system should explicitly represent conflicts among propositions.

UI may show:

``` text
Mara says the caravan left Monday.
Ledger records Tuesday.
```

Do not automatically resolve contradiction.

## 11. Institutional Knowledge

Institutions possess: - records; - reports; - rules; - decisions; -
confidence; - authorized interpretations.

Institutional state is not telepathically copied to members.

An authority may decide:

``` text
Probable theft by Daro
→ question Daro
```

even when ground truth implicates Nera.

This is valid if the decision follows available institutional evidence.

## 12. Epistemic Actions

Minimum: - Observe - Ask - Tell - Verify - Accuse - Deny - Persuade -
Deceive - Threaten - RequestSecrecy - Report - Record -
InspectEvidence - CompareClaims

## 13. Debug Requirements

For any belief: \> Why does this actor believe this?

Return: - originating observations; - claims received; - source
relationships; - evidence; - contradictions; - update history.

For any claim: \> Where did this come from?

Return complete provenance.

For any institutional decision: \> Which known propositions/evidence
justified this?

## 14. Prototype Invariants

-   No knowledge teleportation.
-   No global crime flag automatically informs authorities.
-   Claims preserve source.
-   False claims remain false in world truth.
-   Evidence can contradict social consensus.
-   Actors may confidently believe false propositions.
-   Player UI never labels a claim "false" unless the character can
    establish that.

## Epistemic Frontiers and Economic Knowledge

The epistemic model also governs scientific, technical, ecological, and economic knowledge.

### Economic knowledge

An actor does not query the authoritative trade graph for the cheapest source unless they actually possess equivalent knowledge. They may know prices, suppliers, routes, shortages, contracts, or rumors with varying provenance and freshness.

### Epistemic frontiers

Some truths may be unknown to civilization itself.

```text
unknown phenomenon
→ hypothesis
→ experiment / observation
→ evidence
→ claim
→ competing belief
→ institutional acceptance
→ teaching / technology / economic adoption
```

This allows lore and techniques to originate during play rather than merely being hidden encyclopedia entries.

### Diffusion of discoveries

Useful discoveries can spread through observation, teaching, rumor, records, espionage, institutions, and repeated independent discovery. NPCs may therefore learn player-created exploits or techniques through valid causal channels. Counters must follow the same rule; no actor receives strategic knowledge merely because a build has become strong globally.

See `PROCEDURAL_VARIANCE_CONTRACT.md` and `ECONOMY_AND_RESOURCE_CIRCULATION.md`.
