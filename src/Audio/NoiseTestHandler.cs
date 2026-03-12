using AudioNode.Devices;
using NAudio.Wave;

namespace AudioNode.Audio;

/// <summary>
/// Tests microphone noise cancellation by recording audio samples and analyzing the percentage of silent samples to detect issues.
/// </summary>
public class NoiseTestHandler : INoiseTestHandler
{
    private readonly List<int> _samples = [];
    private IWaveIn? _inputSink;

    private readonly IDeviceProvider _deviceProvider;

    public NoiseTestHandler(IDeviceProvider deviceProvider)
    {
        _deviceProvider = deviceProvider;
    }

    public bool IsTesting { get; private set; }

    public void Start()
    {
        if (IsTesting)
        {
            _inputSink?.StopRecording();
            _samples.Clear();
        }
        IsTesting = true;

        _inputSink = _deviceProvider.GetInputDeviceSink();
        _inputSink.DataAvailable += InputSinkOnDataAvailable;

        _inputSink.StartRecording();
    }

    public bool Stop()
    {
        if (!IsTesting)
        {
            throw new InvalidOperationException("Noise Cancellation Test is not in process.");
        }
        _inputSink?.StopRecording();
        var isBroken = DetectNoiseCancellationIssues();
        _samples.Clear();
        IsTesting = false;
        return !isBroken;
    }

    private bool DetectNoiseCancellationIssues()
    {
        var totalSamples = _samples.Count;
        if (totalSamples == 0) return false;
        var silentSamples = _samples.Count(x => x is < 10 and > -10);
        // Returns true if less than 50% of samples are silent (indicates noise cancellation is broken)
        return silentSamples < totalSamples * 0.5;
    }

    private void InputSinkOnDataAvailable(object? sender, WaveInEventArgs waveInEventArgs)
    {
        // Captures only the last sample from the buffer for noise detection
        short bufferData = 0;
        for (var index = 0; index < waveInEventArgs.BytesRecorded; index += 2)
        {
            bufferData = BitConverter.ToInt16(waveInEventArgs.Buffer, index);
        }
        _samples.Add(bufferData);
    }

    public void Dispose()
    {
        _inputSink?.StopRecording();
        _inputSink?.Dispose();
    }
}