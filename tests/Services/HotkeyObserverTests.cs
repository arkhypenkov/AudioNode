using AudioNode.Services;
using Gma.System.MouseKeyHook;

namespace AudioNode.Tests.Services;

public class HotkeyObserverTests
{
    private readonly Mock<IKeyboardMouseEvents> _inputEventsMock;
    private readonly AppOptions _options;

    public HotkeyObserverTests()
    {
        _inputEventsMock = new Mock<IKeyboardMouseEvents>();
        _options = new AppOptions
        {
            Hotkey = "Ctrl+Shift+M",
            PreventDefaultHotkeyBehavior = true
        };
    }

    [Fact]
    public void Observe_WithValidHotkey_ShouldSubscribeToKeyDownEvent()
    {
        // Arrange
        var sut = new HotkeyObserver(_options, _inputEventsMock.Object);

        // Act
        sut.Observe();

        // Assert
        _inputEventsMock.VerifyAdd(x => x.KeyDown += It.IsAny<KeyEventHandler>(), Times.Once);
    }

    [Fact]
    public void Observe_WithEmptyHotkey_ShouldNotSubscribe()
    {
        // Arrange
        var emptyOptions = new AppOptions { Hotkey = "" };
        var sut = new HotkeyObserver(emptyOptions, _inputEventsMock.Object);

        // Act
        sut.Observe();

        // Assert
        _inputEventsMock.VerifyAdd(x => x.KeyDown += It.IsAny<KeyEventHandler>(), Times.Never);
    }

    [Theory]
    [InlineData("Ctrl+M")]
    [InlineData("Shift+M")]
    [InlineData("Alt+M")]
    [InlineData("Ctrl+Shift+M")]
    [InlineData("Ctrl+Alt+M")]
    public void Observe_WithDifferentModifiers_ShouldParse(string hotkey)
    {
        // Arrange
        var options = new AppOptions { Hotkey = hotkey };
        var sut = new HotkeyObserver(options, _inputEventsMock.Object);

        // Act & Assert
        Should.NotThrow(() => sut.Observe());
    }

    [Fact]
    public void Observe_WithInvalidKey_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidOptions = new AppOptions { Hotkey = "Ctrl+InvalidKey" };
        var sut = new HotkeyObserver(invalidOptions, _inputEventsMock.Object);

        // Act & Assert
        Should.Throw<ArgumentException>(() => sut.Observe());
    }

    [Fact]
    public void Observe_WithMultipleNonModifierKeys_ShouldThrowArgumentException()
    {
        // Arrange
        var invalidOptions = new AppOptions { Hotkey = "M+N" };
        var sut = new HotkeyObserver(invalidOptions, _inputEventsMock.Object);

        // Act & Assert
        Should.Throw<ArgumentException>(() => sut.Observe());
    }

    [Fact]
    public void HotkeyPressed_WhenMatchingKeyPressed_ShouldRaiseEvent()
    {
        // Arrange
        var sut = new HotkeyObserver(_options, _inputEventsMock.Object);
        var eventRaised = false;
        sut.HotkeyPressed += () => eventRaised = true;

        KeyEventHandler handler = null!;
        _inputEventsMock.SetupAdd(x => x.KeyDown += It.IsAny<KeyEventHandler>())
            .Callback<KeyEventHandler>(h => handler = h);
        sut.Observe();

        // Act
        var args = new KeyEventArgs(Keys.M | Keys.Control | Keys.Shift);
        handler?.Invoke(null, args);

        // Assert
        eventRaised.ShouldBeTrue();
    }

    [Fact]
    public void HotkeyPressed_WithPreventDefaultBehavior_ShouldSetHandled()
    {
        // Arrange
        var sut = new HotkeyObserver(_options, _inputEventsMock.Object);
        KeyEventHandler handler = null!;
        _inputEventsMock.SetupAdd(x => x.KeyDown += It.IsAny<KeyEventHandler>())
            .Callback<KeyEventHandler>(h => handler = h);
        sut.Observe();

        // Act
        var args = new KeyEventArgs(Keys.M | Keys.Control | Keys.Shift);
        handler?.Invoke(null, args);

        // Assert
        args.Handled.ShouldBeTrue();
    }

    [Fact]
    public void HotkeyPressed_WithWrongKey_ShouldNotRaiseEvent()
    {
        // Arrange
        var sut = new HotkeyObserver(_options, _inputEventsMock.Object);
        var eventRaised = false;
        sut.HotkeyPressed += () => eventRaised = true;

        KeyEventHandler handler = null!;
        _inputEventsMock.SetupAdd(x => x.KeyDown += It.IsAny<KeyEventHandler>())
            .Callback<KeyEventHandler>(h => handler = h);
        sut.Observe();

        // Act
        var args = new KeyEventArgs(Keys.N | Keys.Control | Keys.Shift);
        handler?.Invoke(null, args);

        // Assert
        eventRaised.ShouldBeFalse();
    }

    [Fact]
    public void Dispose_ShouldUnsubscribeFromKeyDownEvent()
    {
        // Arrange
        var sut = new HotkeyObserver(_options, _inputEventsMock.Object);
        sut.Observe();

        // Act
        sut.Dispose();

        // Assert
        _inputEventsMock.VerifyRemove(x => x.KeyDown -= It.IsAny<KeyEventHandler>(), Times.Once);
    }
}
