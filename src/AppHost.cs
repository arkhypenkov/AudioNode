using AudioNode.Audio;
using AudioNode.Services;

namespace AudioNode;

/// <summary>
/// Main application host that manages the system tray icon, coordinates audio operations, and handles user interactions.
/// </summary>
public class AppHost : IDisposable
{
    private const string UnmutedIcon = @"Assets\favicon-unmuted.ico";
    private const string NeutralIcon = @"Assets\favicon-neutral.ico";
    private const string MutedIcon = @"Assets\favicon-muted.ico";

    private readonly ISettingsService _settings;
    private readonly IHotkeyObserver _hotkey;
    private readonly IAudioDispatcher _audio;
    private readonly NotifyIcon _tray;

    public AppHost(IAudioDispatcher audio, IHotkeyObserver hotkey, ISettingsService settings)
    {
        _settings = settings;
        _hotkey = hotkey;
        _audio = audio;

        _tray = BuildTrayIcon();
    }

    public void Run()
    {
        _tray.Visible = true;
        ExecuteSafely(() => _hotkey.Observe(), true);
        _hotkey.HotkeyPressed += ToggleMute;

        if (_settings.TestNoiseCancellationOnStart)
        {
            RunTestAndHandleResult();
        }
        Application.Run();
    }

    private NotifyIcon BuildTrayIcon()
    {
        var builder = new TrayIconBuilder();

        builder.SetIcon(_audio.IsMuted ? MutedIcon : UnmutedIcon);
        builder.AddMouseClickHandler(OnMouseClick);
        builder.AddContextMenuItem("Mute/Unmute", NeutralIcon, ToggleMute);
        builder.AddContextMenuItem("Toggle loopback", () => _audio.ToggleLoopback());
        builder.AddContextMenuItem("Start noise test", RunTestAndHandleResult);
        builder.AddContextSubMenu("Settings", menu =>
        {
            if (_settings.ShowVoiceConfigurationOption)
            {
                menu.DropDownItems.Add("Open voice configuration", null, (_, _) => _settings.OpenVoiceConfiguration());
            }
            menu.DropDownItems.Add("Open settings file", null, (_, _) => _settings.OpenSettingsFile());
            AddAutostartItem(menu, _settings.IsAutostartEnabled);
        });
        builder.AddContextMenuSeparator();
        builder.AddContextMenuItem("Exit app", Application.Exit);
        return builder.Build();
    }

    private async void RunTestAndHandleResult()
    {
        try
        {
            var testPassed = await _audio.StartNoiseCancellationTestAsync();

            if (!testPassed)
            {
                MessageBox.Show("Microphone noise cancellation appears to be working incorrectly.",
                    "Noise Cancellation Test Result", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, "AudioNode", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void ToggleMute()
    {
        _audio.ToggleMute();
        SwitchIcon(_audio.IsMuted);
    }

    private void AddAutostartItem(ToolStripMenuItem menu, bool enabled)
    {
        var add = new ToolStripMenuItem("Add to autostart", null, (_, _) =>
        {
            ExecuteSafely(() =>
            {
                _settings.AddAppToAutostart();
                // Dynamically rebuilds menu item after registry change
                menu.DropDownItems.RemoveByKey("autostart:add");
                AddAutostartItem(menu, _settings.IsAutostartEnabled);
            });
        }, "autostart:add");

        var remove = new ToolStripMenuItem("Remove from autostart", null, (_, _) =>
        {
            ExecuteSafely(() =>
            {
                _settings.RemoveFromAutostart();
                // Dynamically rebuilds menu item after registry change
                menu.DropDownItems.RemoveByKey("autostart:remove");
                AddAutostartItem(menu, _settings.IsAutostartEnabled);
            });
        }, "autostart:remove");

        menu.DropDownItems.Add(enabled ? remove : add);
    }

    private void ExecuteSafely(Action action, bool propagate = false)
    {
        try
        {
            action();
        }
        catch (Exception e)
        {
            MessageBox.Show(e.Message, "AudioNode", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (propagate)
            {
                throw;
            }
        }
    }

    private void SwitchIcon(bool isMuted)
    {
        var iconPath = isMuted ? MutedIcon : UnmutedIcon;
        _tray.Icon = new Icon(iconPath);
    }

    private void OnMouseClick(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Right)
        {
            ToggleMute();
        }
    }

    public void Dispose()
    {
        _tray.Visible = false;
        _hotkey.Dispose();
        _audio.Dispose();
        _tray.Dispose();
    }
}