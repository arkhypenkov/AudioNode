using AudioNode.Devices;
using NAudio.Wave;

namespace AudioNode.Audio;

/// <summary>
/// Routes microphone input directly to speakers by capturing audio data and forwarding it to the output device in real-time.
/// </summary>
public class StartLoopbackHandler : ILoopbackHandler
{
    private readonly IDeviceProvider _deviceProvider;

    private BufferedWaveProvider? _waveProvider;
    private IWavePlayer? _outputSink;
    private IWaveIn? _inputSink;

    public StartLoopbackHandler(IDeviceProvider deviceProvider)
    {
        _deviceProvider = deviceProvider;
    }

    public bool IsLoopbackEnabled { get; private set; }

    public void Enable()
    {
        IsLoopbackEnabled = true;

        _inputSink = _deviceProvider.GetInputDeviceSink();
        _inputSink.DataAvailable += InputSinkOnDataAvailable;
        _waveProvider = new BufferedWaveProvider(_inputSink.WaveFormat);

        _outputSink = _deviceProvider.GetOutputDeviceSink();
        _outputSink.Init(_waveProvider);

        _outputSink.Play();
        _inputSink.StartRecording();
    }

    public void Disable()
    {
        IsLoopbackEnabled = false;

        _inputSink?.StopRecording();
        _waveProvider?.ClearBuffer();
        _outputSink?.Stop();
    }

    private void InputSinkOnDataAvailable(object? sender, WaveInEventArgs waveInEventArgs)
    {
        _waveProvider?.AddSamples(waveInEventArgs.Buffer, 0, waveInEventArgs.BytesRecorded);
    }

    public void Dispose()
    {
        _inputSink?.StopRecording();
        _inputSink?.Dispose();
        _outputSink?.Stop();
        _outputSink?.Dispose();
        _waveProvider?.ClearBuffer();
    }
}