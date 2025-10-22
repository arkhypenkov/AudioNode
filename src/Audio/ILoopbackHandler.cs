namespace AudioNode.Audio;

public interface ILoopbackHandler : IDisposable
{
    public bool IsLoopbackEnabled { get; }
    public void Enable();
    public void Disable();
}