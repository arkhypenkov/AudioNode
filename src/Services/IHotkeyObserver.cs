namespace AudioNode.Services;

public interface IHotkeyObserver : IDisposable
{
    public event Action? HotkeyPressed;
    public void Observe();
}