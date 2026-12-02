using Hexa.NET.MiniAudio;

namespace CodenameTunog.Core.Native.Audio;

public enum SoundFlags
{
    None = 0,

    /// <summary>
    /// Indicates whether audio data is streamed on disk or loaded entirely in memory.
    /// </summary>
    Streaming = 1 << 0,

    /// <summary>
    /// Indicates whether audio data is decoded immediately rather than being streamed or decoded on demand.
    /// </summary>
    DecodeImmediate = 1 << 1,

    /// <summary>
    /// Indicates whether the time of audio data is unknown at the time of loading.
    /// </summary>
    UnknownLength = 1 << 2,
}

public sealed unsafe class AudioDevice(MaEngine* engine, AudioDeviceDesc deviceDesc) : IDisposable
{
    readonly List<AudioSound> sounds = [];

    ~AudioDevice() => Dispose(false);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (!disposing) return;

        if (engine != null)
        {
            AudioSound[] snapshot = [..sounds];

            foreach (var sound in snapshot)
            {
                sound.Dispose();
            }

            MiniAudio.EngineUninit(engine);
            NativeAlloc.Free(ref engine);
        }
    }

    public AudioDeviceDesc Description => deviceDesc;
    public float Gain
    {
        get => MiniAudio.EngineGetVolume(engine);
        set => MiniAudio.EngineSetVolume(engine, value);
    }

    public AudioSound CreateSoundFromFile(string path, SoundFlags flags)
    {
        var maFlags = Helper.Convert(flags);

        var pSound = NativeAlloc.AllocZeroed<MaSound>();
        try
        {
            MiniAudio.SoundInitFromFile(engine, path, (uint)maFlags, null, null, pSound).CheckError();
        }
        catch
        {
            NativeAlloc.Free(ref pSound);
            throw;
        }

        var sound = new AudioSound(pSound);
        sounds.Add(sound);
        return sound;
    }

    public void Update()
    {
        foreach (var sound in sounds.ToArray())
        {
            sound.Update();
        }
    }
}
