namespace AudioNode.Services;

/// <summary>
/// Builder for constructing NotifyIcon.
/// </summary>
public class TrayIconBuilder
{
    private NotifyIcon? _tray;

    public TrayIconBuilder()
    {
        CreateTray();
    }

    public void AddMouseClickHandler(MouseEventHandler handler)
    {
        _tray!.MouseClick += handler;
    }

    public void CreateTray()
    {
        if (_tray != null)
        {
            _tray.Visible = false;
            _tray.Dispose();
        }
        _tray = new NotifyIcon
        {
            Visible = false,
            Text = "AudioNode",
            ContextMenuStrip = new ContextMenuStrip()
        };
    }

    public void SetIcon(string iconPath)
    {
        _tray!.Icon = new Icon(iconPath);
    }

    public void AddContextMenuItem(string text, Action onClick)
    {
        _tray!.ContextMenuStrip!.Items.Add(text, null, (_, _) => onClick());
    }

    public void AddContextMenuSeparator()
    {
        _tray!.ContextMenuStrip!.Items.Add(new ToolStripSeparator());
    }

    public void AddContextSubMenu(string text, Action<ToolStripMenuItem> configure)
    {
        var menuItem = new ToolStripMenuItem(text);
        configure(menuItem);
        _tray!.ContextMenuStrip!.Items.Add(menuItem);
    }

    public void AddContextMenuItem(string text, string iconPath, Action onClick)
    {
        _tray!.ContextMenuStrip!.Items.Add(text, new Bitmap(iconPath), (_, _) => onClick());
    }

    public NotifyIcon Build()
    {
        return _tray!;
    }
}