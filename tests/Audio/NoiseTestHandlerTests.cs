using AudioNode.Audio;
using AudioNode.Devices;
using NAudio.Wave;

namespace AudioNode.Tests.Audio;

public class NoiseTestHandlerTests
{
    private readonly Mock<IDeviceProvider> _deviceProviderMock;
    private readonly Mock<IWaveIn> _waveInMock;
    private readonly NoiseTestHandler _sut;

    public NoiseTestHandlerTests()
    {
        _deviceProviderMock = new Mock<IDeviceProvider>();
        _waveInMock = new Mock<IWaveIn>();

        _deviceProviderMock.Setup(x => x.GetInputDeviceSink()).Returns(_waveInMock.Object);

        _sut = new NoiseTestHandler(_deviceProviderMock.Object);
    }

    [Fact]
    public void IsTesting_InitiallyFalse()
    {
        // Arrange

        // Act
        var result = _sut.IsTesting;

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Start_ShouldSetIsTestingToTrue()
    {
        // Arrange

        // Act
        _sut.Start();

        // Assert
        _sut.IsTesting.ShouldBeTrue();
    }

    [Fact]
    public void Start_ShouldGetInputDeviceSinkAndStartRecording()
    {
        // Arrange

        // Act
        _sut.Start();

        // Assert
        _deviceProviderMock.Verify(x => x.GetInputDeviceSink(), Times.Once);
        _waveInMock.Verify(x => x.StartRecording(), Times.Once);
    }

    [Fact]
    public void Start_WhenAlreadyTesting_ShouldStopPreviousRecording()
    {
        // Arrange
        _sut.Start();

        // Act
        _sut.Start();

        // Assert
        _waveInMock.Verify(x => x.StopRecording(), Times.Once);
    }

    [Fact]
    public void Stop_WhenNotTesting_ShouldThrowInvalidOperationException()
    {
        // Arrange

        // Act & Assert
        Should.Throw<InvalidOperationException>(() => _sut.Stop());
    }

    [Fact]
    public void Stop_ShouldStopRecordingAndSetIsTestingToFalse()
    {
        // Arrange
        _sut.Start();

        // Act
        _sut.Stop();

        // Assert
        _waveInMock.Verify(x => x.StopRecording(), Times.Once);
        _sut.IsTesting.ShouldBeFalse();
    }

    [Fact]
    public void Stop_WithMostlySilentSamples_ShouldReturnTrue()
    {
        // Arrange
        _sut.Start();

        // Simulate DataAvailable events with silent samples
        var silentBuffer = new byte[4];
        BitConverter.GetBytes((short)5).CopyTo(silentBuffer, 0);
        BitConverter.GetBytes((short)3).CopyTo(silentBuffer, 2);

        _waveInMock.Raise(x => x.DataAvailable += null, new WaveInEventArgs(silentBuffer, 4));

        // Act
        var result = _sut.Stop();

        // Assert
        result.ShouldBeTrue();
    }

    [Fact]
    public void Stop_WithMostlyNoisySamples_ShouldReturnFalse()
    {
        // Arrange
        _sut.Start();

        // Simulate DataAvailable events with noisy samples
        var noisyBuffer = new byte[4];
        BitConverter.GetBytes((short)100).CopyTo(noisyBuffer, 0);
        BitConverter.GetBytes((short)200).CopyTo(noisyBuffer, 2);

        _waveInMock.Raise(x => x.DataAvailable += null, new WaveInEventArgs(noisyBuffer, 4));

        // Act
        var result = _sut.Stop();

        // Assert
        result.ShouldBeFalse();
    }

    [Fact]
    public void Dispose_ShouldStopRecordingAndDisposeWaveIn()
    {
        // Arrange
        _sut.Start();

        // Act
        _sut.Dispose();

        // Assert
        _waveInMock.Verify(x => x.StopRecording(), Times.Once);
        _waveInMock.Verify(x => x.Dispose(), Times.Once);
    }
}
