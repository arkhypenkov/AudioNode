using NAudio.Wave;

namespace AudioNode.Audio;

public class OutputAudioHandler : IOutputAudioHandler
{
    public void PlayAudioFromFile(string filePath)
    {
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