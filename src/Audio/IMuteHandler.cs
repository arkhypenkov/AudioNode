namespace AudioNode.Audio;

public interface IMuteHandler : IDisposable
{
    public bool IsMuted { get; }
    public void Enable();
    public void Disable();
}