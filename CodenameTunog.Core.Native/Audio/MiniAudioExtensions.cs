using Hexa.NET.MiniAudio;

namespace CodenameTunog.Core.Native.Audio;

public static class MiniAudioExtensions
{
    public static void CheckError(this MaResult result)
    {
        if (result != MaResult.Success) throw new MiniAudioException(result);
    }
}
