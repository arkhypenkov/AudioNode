using AudioNode.Audio;

namespace AudioNode.Tests.Audio;

public class AudioDispatcherTests
{
    private readonly Mock<IMuteHandler> _muteHandlerMock;
    private readonly Mock<ILoopbackHandler> _loopbackHandlerMock;
    private readonly Mock<INoiseTestHandler> _noiseTestHandlerMock;
    private readonly Mock<IOutputAudioHandler> _outputAudioHandlerMock;
    private readonly AudioDispatcher _sut;

    public AudioDispatcherTests()
    {
        _muteHandlerMock = new Mock<IMuteHandler>();
        _loopbackHandlerMock = new Mock<ILoopbackHandler>();
        _noiseTestHandlerMock = new Mock<INoiseTestHandler>();
        _outputAudioHandlerMock = new Mock<IOutputAudioHandler>();

        _sut = new AudioDispatcher(
            _muteHandlerMock.Object,
            _loopbackHandlerMock.Object,
            _noiseTestHandlerMock.Object,
            _outputAudioHandlerMock.Object);
    }

    [Fact]
    public void IsMuted_ShouldReturnMuteHandlerState()
    {
        // Arrange
        _muteHandlerMock.Setup(x => x.IsMuted).Returns(true);

        // Act
        var result = _sut.IsMuted;

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void ToggleMute_WhenMuted_ShouldDisableMuteAndPlayUnmuteSound()
    {
        // Arrange
        _muteHandlerMock.SetupSequence(x => x.IsMuted).Returns(true).Returns(false);

        // Act
        _sut.ToggleMute();

        // Assert
        _muteHandlerMock.Verify(x => x.Disable(), Times.Once);
        _outputAudioHandlerMock.Verify(x => x.PlayAudioFromFile(@"Assets\unmute.mp3"), Times.Once);
    }

    [Fact]
    public void ToggleMute_WhenUnmuted_ShouldEnableMuteAndPlayMuteSound()
    {
        // Arrange
        _muteHandlerMock.SetupSequence(x => x.IsMuted).Returns(false).Returns(true);

        // Act
        _sut.ToggleMute();

        // Assert
        _muteHandlerMock.Verify(x => x.Enable(), Times.Once);
        _outputAudioHandlerMock.Verify(x => x.PlayAudioFromFile(@"Assets\mute.mp3"), Times.Once);
    }

    [Fact]
    public void ToggleLoopback_WhenEnabled_ShouldDisableLoopback()
    {
        // Arrange
        _loopbackHandlerMock.Setup(x => x.IsLoopbackEnabled).Returns(true);

        // Act
        _sut.ToggleLoopback();

        // Assert
        _loopbackHandlerMock.Verify(x => x.Disable(), Times.Once);
    }

    [Fact]
    public void ToggleLoopback_WhenDisabled_ShouldEnableLoopback()
    {
        // Arrange
        _loopbackHandlerMock.Setup(x => x.IsLoopbackEnabled).Returns(false);

        // Act
        _sut.ToggleLoopback();

        // Assert
        _loopbackHandlerMock.Verify(x => x.Enable(), Times.Once);
    }

    [Fact]
    public async Task StartNoiseCancellationTestAsync_WhenTestInProgress_ShouldThrowException()
    {
        // Arrange
        _noiseTestHandlerMock.Setup(x => x.IsTesting).Returns(true);

        // Act & Assert
        await Should.ThrowAsync<Exception>(() => _sut.StartNoiseCancellationTestAsync());
    }

    [Fact]
    public async Task StartNoiseCancellationTestAsync_ShouldStartTestAndReturnResult()
    {
        // Arrange
        _noiseTestHandlerMock.Setup(x => x.IsTesting).Returns(false);
        _noiseTestHandlerMock.Setup(x => x.Stop()).Returns(true);

        // Act
        var result = await _sut.StartNoiseCancellationTestAsync();

        // Assert
        result.ShouldBeTrue();
        _noiseTestHandlerMock.Verify(x => x.Start(), Times.Once);
        _noiseTestHandlerMock.Verify(x => x.Stop(), Times.Once);
    }

    [Fact]
    public async Task StartNoiseCancellationTestAsync_WhenTestFails_ShouldReturnFalse()
    {
        // Arrange
        _noiseTestHandlerMock.Setup(x => x.IsTesting).Returns(false);
        _noiseTestHandlerMock.Setup(x => x.Stop()).Returns(false);

        // Act
        var result = await _sut.StartNoiseCancellationTestAsync();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Dispose_ShouldDisposeAllHandlers()
    {
        // Arrange

        // Act
        _sut.Dispose();

        // Assert
        _muteHandlerMock.Verify(x => x.Dispose(), Times.Once);
        _loopbackHandlerMock.Verify(x => x.Dispose(), Times.Once);
        _noiseTestHandlerMock.Verify(x => x.Dispose(), Times.Once);
    }
}
