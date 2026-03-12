namespace AudioNode.Audio;

/// <summary>
/// Coordinates audio operations by delegating to specialized handlers.
/// </summary>
public class AudioDispatcher : IAudioDispatcher
{
    private readonly IOutputAudioHandler _outputAudio;
    private readonly INoiseTestHandler _noiseTest;
    private readonly ILoopbackHandler _loopback;
    private readonly IMuteHandler _mute;

    public bool IsMuted => _mute.IsMuted;

    public AudioDispatcher(IMuteHandler mute, ILoopbackHandler loopback, INoiseTestHandler noiseTest,
        IOutputAudioHandler outputAudio)
    {
        _mute = mute;
        _loopback = loopback;
        _noiseTest = noiseTest;
        _outputAudio = outputAudio;
    }

    public async Task<bool> StartNoiseCancellationTestAsync()
    {
        if (_noiseTest.IsTesting)
        {
            throw new Exception("Noise Cancellation Test is in process.");
        }

        _noiseTest.Start();

        await Task.Delay(5000);

        var isWorking = _noiseTest.Stop();
        return isWorking;
    }


    public void ToggleLoopback()
    {
        if (_loopback.IsLoopbackEnabled)
        {
            _loopback.Disable();
        }
        else
        {
            _loopback.Enable();
        }
    }

    public void ToggleMute()
    {
        if (_mute.IsMuted)
        {
            _mute.Disable();
        }
        else
        {
            _mute.Enable();
        }

        var file = _mute.IsMuted ? @"Assets\mute.mp3" : @"Assets\unmute.mp3";
        _outputAudio.PlayAudioFromFile(file);
    }

    public void Dispose()
    {
        _mute.Dispose();
        _loopback.Dispose();
        _noiseTest.Dispose();
    }
}