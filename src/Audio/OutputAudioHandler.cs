using NAudio.Wave;

namespace AudioNode.Audio;

/// <summary>
/// Plays audio files.
/// </summary>
public class OutputAudioHandler : IOutputAudioHandler
{
    public void PlayAudioFromFile(string filePath)
    {
        // Plays audio on a separate background thread to avoid blocking the UI
        var audioThread = new Thread(() =>
        {
            using var audioFile = new AudioFileReader(filePath);
            using var outputDevice = new WaveOutEvent();

            outputDevice.Init(audioFile);
            outputDevice.Play();
            var time = (int)Math.Ceiling(audioFile.TotalTime.TotalMilliseconds);
            Thread.Sleep(time);
        })
        {
            IsBackground = true
        };
        audioThread.Start();
    }
}