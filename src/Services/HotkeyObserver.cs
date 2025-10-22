using Gma.System.MouseKeyHook;

namespace AudioNode.Services;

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
        _inputEvents.KeyDown += OnKeyDown;
        ParseHotkeys(options.Hotkey);
        _options = options;
    }
    
    private void ParseHotkeys(string hotkey)
    {
        var parts = hotkey.Split('+', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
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
                    if (_key != Keys.None)
                    {
                        throw new ArgumentException("Multiple hotkeys specified. " +
                                                    "Only one hotkey is allowed with multiple modifiers.");
                    }

                    _key = key;
                    break;
            }
        }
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