using CodenameTunog.Core.Native.Audio;

namespace CodenameTunog.Core.Audio;

public interface IPlaybackManager
{
    public AudioPlayback? GetAudioPlayback();
    public List<AudioDeviceInfo> GetPlaybackDevices();
    public void ChangePlaybackDevice(in AudioDeviceDesc deviceDesc);
    public void LoadPlaybackFromFile(string path);
    public void RunUpdate();
}

// SINGLETON
public sealed class PlaybackManager : IPlaybackManager
{
    static readonly PlaybackManager INSTANCE = new();
    public static PlaybackManager Get() => INSTANCE;

    readonly AudioAdapter adapter = new();
    AudioDevice currentDevice = null!;
    AudioSound? currentSound = null;
    AudioPlayback? currentPlayback = null;

    public void Initialize()
    {
        adapter.Initialize();

        currentDevice = adapter.CreatePlaybackDevice(new()
        {
            Id = 0,
            SampleRate = 0,
            Channels = 0,
        }); 
    }

    public AudioPlayback? GetAudioPlayback() => currentPlayback;

    public List<AudioDeviceInfo> GetPlaybackDevices()
    {
        adapter.RefreshDevices();
        return adapter.GetDevices();
    }

    public void ChangePlaybackDevice(in AudioDeviceDesc deviceDesc)
    {
        currentDevice.Dispose();
        currentDevice = adapter.CreatePlaybackDevice(deviceDesc);

        if (currentPlayback != null)
        {
            currentPlayback.Change(currentDevice);
        }
    }

    public void LoadPlaybackFromFile(string path)
    {
        currentSound?.Dispose();
        currentSound = currentDevice.CreateSoundFromFile(path, SoundFlags.Streaming);

        if (currentPlayback == null)
        {
            currentPlayback = new AudioPlayback(currentDevice, currentSound);
        }
        else
        {
            currentPlayback.Change(currentDevice, currentSound);
        }
    }

    public void RunUpdate()
    {
        currentPlayback?.Update();
    }
}
