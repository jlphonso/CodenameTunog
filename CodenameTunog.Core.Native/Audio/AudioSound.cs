using Hexa.NET.MiniAudio;

namespace CodenameTunog.Core.Native.Audio;

public enum PanMode
{
    Balance,
    Pan,
}

public enum PlaybackState
{
    Initial,
    Playing,
    Paused,
    Stopped,
}

public sealed unsafe class AudioSound(MaSound* sound) : IDisposable
{
    PlaybackState state;

    ~AudioSound() => Dispose(false);

    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    private void Dispose(bool disposing)
    {
        if (sound == null)
            return;

        if (disposing)
        {
            MiniAudio.SoundUninit(sound);
            NativeAlloc.Free(ref sound);
        }
    }

    public float Gain
    {
        get => MiniAudio.SoundGetVolume(sound);
        set => MiniAudio.SoundSetVolume(sound, value);
    }
    public bool Looping
    {
        get => MiniAudio.SoundIsLooping(sound) != 0;
        set => MiniAudio.SoundSetLooping(sound, value ? 1u : 0u);
    }
    public float Pitch
    {
        get => MiniAudio.SoundGetPitch(sound);
        set => MiniAudio.SoundSetPitch(sound, value);
    }
    public float Pan
    {
        get => MiniAudio.SoundGetPan(sound);
        set => MiniAudio.SoundSetPan(sound, value);
    }
    public PanMode PanMode
    {
        get => Helper.ConvertBack(MiniAudio.SoundGetPanMode(sound));
        set => MiniAudio.SoundSetPanMode(sound, Helper.Convert(value));
    }
    public PlaybackState State
    {
        get => state;
        private set => OnStateChanged(value);
    }

    public event EventHandler<PlaybackState>? StateChanged;

    private void OnStateChanged(PlaybackState value)
    {
        if (state == value) return;

        state = value;
        StateChanged?.Invoke(this, value);
    }

    // special case, can error
    public float GetTimePositionSeconds()
    {
        float result = 0;

        MiniAudio.SoundGetCursorInSeconds(sound, ref result).CheckError();
        return result;
    }
    public void SetTimePositionSeconds(float value) => MiniAudio.SoundSeekToSecond(sound, value).CheckError();

    public void Pause()
    {
        MiniAudio.SoundStop(sound).CheckError();
        State = PlaybackState.Paused;
    }

    public void Play()
    {
        MiniAudio.SoundStart(sound).CheckError();
        State = PlaybackState.Playing;
    }

    public void Rewind()
    {
        MiniAudio.SoundSeekToPcmFrame(sound, 0).CheckError();
    }

    public void Stop()
    {
        MiniAudio.SoundStop(sound).CheckError();
        MiniAudio.SoundSeekToPcmFrame(sound, 0).CheckError();
        State = PlaybackState.Stopped;
    }

    public void Update()
    {
        if (state != PlaybackState.Playing) return;

        if (!Looping && MiniAudio.SoundAtEnd(sound) != 0)
        {
            MiniAudio.SoundStop(sound).CheckError();
            MiniAudio.SoundSeekToPcmFrame(sound, 0).CheckError();
            State = PlaybackState.Stopped;
        }
    }
}
