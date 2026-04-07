using AudioNode.Services;

namespace AudioNode.Tests.Services;

public class TrayIconBuilderTests
{
    [Fact]
    public void Build_ShouldReturnNotifyIcon()
    {
        // Arrange
        var builder = new TrayIconBuilder();

        // Act
        var result = builder.Build();

        // Assert
        result.ShouldNotBeNull();
        result.Text.ShouldBe("AudioNode");
    }

    [Fact]
    public void SetIcon_ShouldUpdateIconPath()
    {
        // Arrange
        var builder = new TrayIconBuilder();
        var iconPath = @"Assets\favicon-neutral.ico";

        // Act
        builder.SetIcon(iconPath);
        var result = builder.Build();

        // Assert
        result.Icon.ShouldNotBeNull();
    }

    [Fact]
    public void AddContextMenuItem_ShouldAddMenuItemToContextMenu()
    {
        // Arrange
        var builder = new TrayIconBuilder();

        // Act
        builder.AddContextMenuItem("Test Item", () => { });
        var tray = builder.Build();

        // Assert
        tray.ContextMenuStrip.ShouldNotBeNull();
        tray.ContextMenuStrip.Items.Count.ShouldBe(1);
        tray.ContextMenuStrip.Items[0].Text.ShouldBe("Test Item");
    }

    [Fact]
    public void AddContextMenuItem_WithIcon_ShouldAddMenuItemWithImage()
    {
        // Arrange
        var builder = new TrayIconBuilder();
        var iconPath = @"Assets\favicon-neutral.ico";

        // Act
        builder.AddContextMenuItem("Test Item", iconPath, () => { });
        var tray = builder.Build();

        // Assert
        tray.ContextMenuStrip.Items[0].Image.ShouldNotBeNull();
    }

    [Fact]
    public void AddContextMenuSeparator_ShouldAddSeparator()
    {
        // Arrange
        var builder = new TrayIconBuilder();

        // Act
        builder.AddContextMenuSeparator();
        var tray = builder.Build();

        // Assert
        tray.ContextMenuStrip.Items[0].ShouldBeOfType<ToolStripSeparator>();
    }

    [Fact]
    public void AddContextSubMenu_ShouldAddSubMenuWithItems()
    {
        // Arrange
        var builder = new TrayIconBuilder();

        // Act
        builder.AddContextSubMenu("Settings", menu =>
        {
            menu.DropDownItems.Add("Option 1");
            menu.DropDownItems.Add("Option 2");
        });
        var tray = builder.Build();

        // Assert
        var subMenu = tray.ContextMenuStrip.Items[0] as ToolStripMenuItem;
        subMenu.ShouldNotBeNull();
        subMenu.Text.ShouldBe("Settings");
        subMenu.DropDownItems.Count.ShouldBe(2);
    }

    [Fact]
    public void CreateTray_ShouldResetTrayIcon()
    {
        // Arrange
        var builder = new TrayIconBuilder();
        builder.AddContextMenuItem("Item 1", () => { });

        // Act
        builder.CreateTray();
        var tray = builder.Build();

        // Assert
        tray.ContextMenuStrip!.Items.Count.ShouldBe(0);
    }
}
