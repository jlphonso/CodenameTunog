using Hexa.NET.MiniAudio;

namespace CodenameTunog.Core.Native.Audio;

public static class Helper
{
    public static MaSoundFlags Convert(SoundFlags flags)
    {
        MaSoundFlags result = 0;
        if ((flags & SoundFlags.Streaming) != 0)
        {
            result |= MaSoundFlags.FlagStream;
        }
        if ((flags & SoundFlags.DecodeImmediate) != 0)
        {
            result |= MaSoundFlags.FlagDecode;
        }
        if ((flags & SoundFlags.UnknownLength) != 0)
        {
            result |= MaSoundFlags.FlagUnknownLength;
        }
        return result;
    }

    public static MaPanMode Convert(PanMode value)
    {
        return value switch
        {
            PanMode.Balance => MaPanMode.Balance,
            PanMode.Pan => MaPanMode.Pan,
            _ => throw new NotSupportedException(),
        };
    }

    public static PanMode ConvertBack(MaPanMode value)
    {
        return value switch
        {
            MaPanMode.Balance => PanMode.Balance,
            MaPanMode.Pan => PanMode.Pan,
            _ => throw new NotSupportedException(),
        };
    }
}
