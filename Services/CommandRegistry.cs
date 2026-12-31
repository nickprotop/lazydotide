namespace DotNetIDE;

/// <summary>
/// Structured key binding for direct keyboard dispatch.
/// </summary>
public record KeyBinding(ConsoleKey Key, ConsoleModifiers Modifiers = 0);

public class IdeCommand
{
    public string   Id         { get; set; } = "";
    public string   Label      { get; set; } = "";
    public string   Category   { get; set; } = "";
    public string?  Keybinding { get; set; }
    public KeyBinding? KeyCombo { get; set; }
    public string   Icon       { get; set; } = "  ";
    public Action   Execute    { get; set; } = () => {};
    public int      Priority   { get; set; } = 50;
}

public class CommandRegistry
{
    private readonly List<IdeCommand> _commands = new();
    private readonly Dictionary<(ConsoleKey, ConsoleModifiers), IdeCommand> _keyMap = new();

    public void Register(IdeCommand command)
    {
        _commands.Add(command);
        if (command.KeyCombo != null)
            _keyMap[(command.KeyCombo.Key, command.KeyCombo.Modifiers)] = command;
    }

    public IReadOnlyList<IdeCommand> All => _commands;

    /// <summary>
    /// Look up a command by key combo. Returns null if no command is bound to this key.
    /// </summary>
    public IdeCommand? FindByKey(ConsoleKey key, ConsoleModifiers modifiers) =>
        _keyMap.TryGetValue((key, modifiers), out var cmd) ? cmd : null;
}
