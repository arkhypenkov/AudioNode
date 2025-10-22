namespace AudioNode.Audio;

public interface INoiseTestHandler : IDisposable
{
    public bool IsTesting { get; }
    public void Start();
    public bool Stop();
}