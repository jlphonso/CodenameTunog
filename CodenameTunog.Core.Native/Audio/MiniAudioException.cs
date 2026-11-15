using Hexa.NET.MiniAudio;

namespace CodenameTunog.Core.Native.Audio;

public class MiniAudioException(MaResult result) : Exception($"MiniAudio error: {result}")
{
    public MaResult Result { get; } = result;
}
