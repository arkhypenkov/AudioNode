namespace AudioNode.Services;

public interface ISettingsService
{
    public bool TestNoiseCancellationOnStart { get; }
    public bool ShowVoiceConfigurationOption { get; }
    public bool IsAutostartEnabled { get; }
    public void OpenSettingsFile();
    public void AddAppToAutostart();
    public void RemoveFromAutostart();
    public void OpenVoiceConfiguration();
}