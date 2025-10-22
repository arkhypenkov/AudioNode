namespace AudioNode;

public class AppOptions
{
    public string Hotkey { get; init; } = null!;
    public bool PreventDefaultHotkeyBehavior { get; init; }
    public bool TestNoiseCancellationOnStart { get; init; }
    public string? PathToVoiceConfiguration { get; init; }
}