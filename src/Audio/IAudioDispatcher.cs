namespace AudioNode.Audio;

public interface IAudioDispatcher : IDisposable
{
    public bool IsMuted { get; }
    public void ToggleMute();
    public void ToggleLoopback();
    public Task<bool> StartNoiseCancellationTestAsync();
}
