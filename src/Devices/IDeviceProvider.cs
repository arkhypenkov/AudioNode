using NAudio.CoreAudioApi;
using NAudio.Wave;

namespace AudioNode.Devices;

public interface IDeviceProvider 
{
    public MMDevice GetInputDevice();
    public IWaveIn GetInputDeviceSink();
    public IWavePlayer GetOutputDeviceSink();
}