using System.Diagnostics;
using System.Security;
using Microsoft.Win32;

namespace AudioNode.Services;

/// <summary>
/// Manages application settings, Windows autostart registry entries, and provides access to configuration files.
/// </summary>
public class SettingsService : ISettingsService
{
    private readonly AppOptions _options;

    public SettingsService(AppOptions options)
    {
        _options = options;
        var registry = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", false);
        var value = registry?.GetValue("AudioNode", null);
        IsAutostartEnabled = value != null;
    }

    public bool IsAutostartEnabled { get; private set; }
    public bool TestNoiseCancellationOnStart => _options.TestNoiseCancellationOnStart;
    public bool ShowVoiceConfigurationOption => !string.IsNullOrWhiteSpace(_options.PathToVoiceConfiguration);

    public void OpenVoiceConfiguration()
    {
        if (!ShowVoiceConfigurationOption)
        {
            throw new InvalidOperationException("Voice configuration option is not available.");
        }
        Process.Start(new ProcessStartInfo
        {
            FileName = _options.PathToVoiceConfiguration,
            UseShellExecute = true
        });
    }

    public void OpenSettingsFile()
    {
        var settingsFilePath = Path.Combine(Directory.GetCurrentDirectory(), "settings.ini");
        Process.Start(new ProcessStartInfo
        {
            FileName = settingsFilePath,
            UseShellExecute = true
        });
    }

    public void AddAppToAutostart()
    {
        try
        {
            var registry = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
            registry?.SetValue("AudioNode", Path.Combine(Directory.GetCurrentDirectory(), "AudioNode.exe"));
            IsAutostartEnabled = true;
        }
        catch (Exception e)
        {
            if (e is UnauthorizedAccessException or SecurityException)
            {
                MessageBox.Show("An error occurred: The user does not have the permissions required to modify registry keys.",
                    "AudioNode", MessageBoxButtons.OK, MessageBoxIcon.Error);
                IsAutostartEnabled = false;
            }
        }
    }

    public void RemoveFromAutostart()
    {
        try
        {
            var registry = Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Run", true);
            registry?.DeleteValue("AudioNode", false);
            IsAutostartEnabled = false;
        }
        catch (Exception e)
        {
            if (e is UnauthorizedAccessException or SecurityException)
            {
                MessageBox.Show("An error occurred: The user does not have the permissions required to modify registry keys.",
                    "AudioNode", MessageBoxButtons.OK, MessageBoxIcon.Error);
                IsAutostartEnabled = true;
            }
        }
    }
}