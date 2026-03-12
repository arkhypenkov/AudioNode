using AudioNode.Devices;

namespace AudioNode.Audio;

/// <summary>
/// Manages microphone mute state by controlling the input device's volume endpoint.
/// </summary>
public class MuteHandler : IMuteHandler
{
    private readonly IDeviceProvider _deviceProvider;

    public MuteHandler(IDeviceProvider deviceProvider)
    {
        _deviceProvider = deviceProvider;
    }

    public bool IsMuted => _deviceProvider.GetInputDevice().AudioEndpointVolume.Mute;

    public void Enable()
    {
        _deviceProvider.GetInputDevice().AudioEndpointVolume.Mute = true;
    }

    public void Disable()
    {
        _deviceProvider.GetInputDevice().AudioEndpointVolume.Mute = false;
    }

    public void Dispose()
    {
        _deviceProvider.GetInputDevice().AudioEndpointVolume.Mute = false;
    }
}