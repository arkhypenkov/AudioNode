using Gma.System.MouseKeyHook;

namespace AudioNode.Services;

/// <summary>
/// Monitors global keyboard events and triggers actions when a configured hotkey combination is pressed.
/// </summary>
public class HotkeyObserver : IHotkeyObserver
{
    private readonly IKeyboardMouseEvents _inputEvents;
    private readonly AppOptions _options;

    private Keys _modifiers = Keys.None;
    private Keys _key = Keys.None;

    public event Action? HotkeyPressed;

    public HotkeyObserver(AppOptions options, IKeyboardMouseEvents inputEvents)
    {
        _inputEvents = inputEvents;
        _options = options;
    }

    public void Observe()
    {
        var parts = _options.Hotkey.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length == 0)
        {
            return;
        }
        foreach (var part in parts)
        {
            switch (part.ToLower())
            {
                case "ctrl" or "control":
                    _modifiers |= Keys.Control;
                    break;
                case "shift":
                    _modifiers |= Keys.Shift;
                    break;
                case "alt":
                    _modifiers |= Keys.Alt;
                    break;
                default:
                    if (!Enum.TryParse<Keys>(part, true, out var key))
                    {
                        throw new ArgumentException($"Unknown key: {part}");
                    }
                    // Ensures only one non-modifier key is specified in the hotkey combination
                    if (_key != Keys.None)
                    {
                        throw new ArgumentException("Multiple hotkeys specified. " +
                                                    "Only one hotkey is allowed with multiple modifiers.");
                    }

                    _key = key;
                    break;
            }
        }
        _inputEvents.KeyDown += OnKeyDown;
    }

    private void OnKeyDown(object? sender, KeyEventArgs e)
    {
        if (!(e.KeyCode == _key && _modifiers == e.Modifiers))
        {
            return;
        }
        if (_options.PreventDefaultHotkeyBehavior)
        {
            e.Handled = true;
        }
        HotkeyPressed?.Invoke();
    }

    public void Dispose()
    {
        _inputEvents.KeyDown -= OnKeyDown;
    }
}