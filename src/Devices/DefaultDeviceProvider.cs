using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace AudioNode.Devices;

/// <summary>
/// Provides access to the systems default audio input/output devices.
/// </summary>
public class DefaultDeviceProvider : IDeviceProvider
{
    public IWavePlayer GetOutputDeviceSink()
    {
        return new WaveOut();
    }

    public MMDevice GetInputDevice()
    {
        return new MMDeviceEnumerator().GetDefaultAudioEndpoint(DataFlow.Capture, Role.Multimedia);
    }

    public IWaveIn GetInputDeviceSink()
    {
        var device = GetInputDevice();
        var waveIn = new WaveIn();
        // Uses systems default audio format for compatibility
        waveIn.WaveFormat = device.AudioClient.MixFormat;
        return waveIn;
    }
}