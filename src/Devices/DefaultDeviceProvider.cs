using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace AudioNode.Devices;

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
        waveIn.WaveFormat = device.AudioClient.MixFormat;
        return waveIn;
    }
}