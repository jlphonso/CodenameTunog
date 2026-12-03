using System.Diagnostics;
using CodenameTunog.Core.Native.Audio;

namespace CodenameTunog.Core.Audio;

public interface IPlaybackManager
{
    public AudioPlayback GetAudioPlayback();
    public AudioDeviceInfo GetCurrentDevice();
    public List<AudioDeviceInfo> GetPlaybackDevices();
    public void ChangePlaybackDevice(in AudioDeviceDesc deviceDesc);
    public bool TryLoadFile(string path);
    public void RunUpdate();
}

// SINGLETON
public sealed class PlaybackManager : IPlaybackManager
{
    static readonly PlaybackManager INSTANCE = new();
    public static PlaybackManager Get() => INSTANCE;

    readonly AudioAdapter adapter = new();
    readonly AudioPlayback currentPlayback = new();
    AudioDevice currentDevice = null!;
    AudioSound? currentSound = null;

    public void Initialize()
    {
        adapter.Initialize();

        currentDevice = adapter.CreatePlaybackDevice(new()
        {
            Id = 0,
            SampleRate = 0,
            Channels = 0,
        });
        currentPlayback.SetDevice(currentDevice);
    }

    public AudioPlayback GetAudioPlayback() => currentPlayback;

    public AudioDeviceInfo GetCurrentDevice()
    {
        // TODO: optimize ts man, just cache the fuck out of it
        foreach (var device in GetPlaybackDevices())
        {
            if (currentDevice.Description.Id == device.Id - 1)
                return device;
        }

        throw new UnreachableException();
    }

    public List<AudioDeviceInfo> GetPlaybackDevices()
    {
        adapter.RefreshDevices();
        return adapter.GetDevices();
    }

    public void ChangePlaybackDevice(in AudioDeviceDesc deviceDesc)
    {
        var oldDevice = currentDevice;
        currentDevice = adapter.CreatePlaybackDevice(deviceDesc);
        currentPlayback.SetDevice(currentDevice);

        if (currentSound is not null)
        {
            currentSound = currentDevice.CreateSoundFromFile(currentPlayback.PlaybackPath, SoundFlags.Streaming);
            currentPlayback.SwitchSound(currentSound);
        }

        oldDevice.Dispose();
    }

    public bool TryLoadFile(string path)
    {
        currentSound?.Dispose();

        try
        {
            currentSound = currentDevice.CreateSoundFromFile(path, SoundFlags.Streaming);
            currentPlayback.SetPlaybackPath(path);
            currentPlayback.SetSound(currentSound);

            return true;
        }
        catch
        {
            return false;
        }
    }

    public void RunUpdate()
    {
        currentPlayback?.Update();
    }
}
