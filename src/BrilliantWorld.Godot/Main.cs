using BrilliantWorld.Core;
using Godot;

public partial class Main : Control
{
    private Accusation _town = new(42);
    private uint _seed = 42;
    private Label _status = null!;
    private RichTextLabel _journal = null!;
    private VBoxContainer _actions = null!;

    public override void _Ready()
    {
        var margin = new MarginContainer();
        margin.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        margin.AddThemeConstantOverride("margin_left", 54);
        margin.AddThemeConstantOverride("margin_right", 54);
        margin.AddThemeConstantOverride("margin_top", 42);
        margin.AddThemeConstantOverride("margin_bottom", 42);
        AddChild(margin);

        var page = new VBoxContainer();
        page.AddThemeConstantOverride("separation", 12);
        margin.AddChild(page);
        var title = new Label { Text = "The Missing Seal" };
        title.AddThemeFontSizeOverride("font_size", 42);
        page.AddChild(title);
        page.AddChild(new Label { Text = "A seal is missing from Mara's storehouse. You have six hours to investigate." });
        _status = new Label();
        _status.AddThemeColorOverride("font_color", new Color("#e1b980"));
        page.AddChild(_status);
        page.AddChild(new HSeparator());
        page.AddChild(new Label { Text = "Investigation journal" });
        _journal = new RichTextLabel { SizeFlagsVertical = SizeFlags.ExpandFill };
        page.AddChild(_journal);
        _actions = new VBoxContainer();
        page.AddChild(_actions);
        Refresh();

        if (System.Array.IndexOf(OS.GetCmdlineUserArgs(), "--smoke") >= 0)
            RunSmoke();
    }

    private void Refresh()
    {
        PlayerView view = _town.View();
        string response = view.Response switch
        {
            TownResponse.DaroCleared => "Daro is cleared.",
            TownResponse.DaroBarred => "Daro is barred from the ferry.",
            _ => "The warden is considering the accusation."
        };
        _status.Text = $"Hour {view.Turn} / {Accusation.LastTurn}   •   {response}";
        _journal.Clear();
        if (view.Journal.Length == 0)
            _journal.AddText("You have collected no leads.");
        foreach (JournalEntry item in view.Journal)
            _journal.AddText($"{item.Statement}\n{item.Source} · {item.Strength}\n\n");

        foreach (Node child in _actions.GetChildren())
        {
            _actions.RemoveChild(child);
            child.QueueFree();
        }
        foreach (Choice choice in view.Choices)
            AddButton(choice.Label, () =>
            {
                _town.TryAct(choice.Action);
                Refresh();
            });
        if (_town.Finished)
            AddButton("Play another case", () =>
            {
                _town = new(++_seed);
                Refresh();
            });
    }

    private void AddButton(string label, System.Action action)
    {
        var button = new Button { Text = label, CustomMinimumSize = new Vector2(0, 32) };
        button.Pressed += action;
        _actions.AddChild(button);
    }

    private void RunSmoke()
    {
        foreach (PlayerAction action in new[] { PlayerAction.AskWarden, PlayerAction.AskWitness,
                     PlayerAction.InspectLedger, PlayerAction.PresentEvidence })
        {
            int index = System.Array.FindIndex(_town.View().Choices, choice => choice.Action == action);
            if (index < 0 || _actions.GetChild(index) is not Button button)
            {
                GD.PushError($"Missing playtest button for {action}.");
                GetTree().Quit(1);
                return;
            }
            button.EmitSignal(BaseButton.SignalName.Pressed);
        }
        bool cleared = _town.Finished && _status.Text.EndsWith("Daro is cleared.", System.StringComparison.Ordinal);
        if (cleared)
            GD.Print("Godot playtest passed.");
        else
            GD.PushError("The graphical client did not present the cleared outcome.");
        GetTree().Quit(cleared ? 0 : 1);
    }
}
