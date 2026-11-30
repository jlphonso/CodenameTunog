using System;
using System.Linq;
using Avalonia.Data.Converters;
using FluentIcons.Common;

namespace CodenameTunog.UI.Converters;

public static class PlayerContainerConverters
{
    public static readonly FuncValueConverter<double, Symbol> VolumeIcon = new(v => v switch
    {
        0 => Symbol.SpeakerMute,
        < 0.35 => Symbol.Speaker1,
        _ => Symbol.Speaker2
    });

    public static readonly FuncValueConverter<int?, string> TimeSeconds = new(
        v => v is null ? "--:--" : ConvertTimeSecondsToString(v.Value)
    );

    public static readonly FuncMultiValueConverter<object?, string> TimeOrDashes = new(values =>
    {
        var list = values.ToList();
        if (list[0] is true && list[1] is int seconds)
            return ConvertTimeSecondsToString(seconds);

        return "--:--";
    });

    internal static string ConvertTimeSecondsToString(int v)
    {
        var hours = v / 3600;
        var minutes = v % 3600 / 60;
        var seconds = v % 60;

        var result = hours >= 1 ? $"{hours:D2}:{minutes:D2}:{seconds:D2}" : $"{minutes:D2}:{seconds:D2}";
        return result;
    }
}
