using System;
using System.Linq;
using Avalonia.Data.Converters;
using FluentIcons.Common;

namespace CodenameTunog.UI.Converters;

public static class MainWindowConverters
{
    public static readonly FuncValueConverter<bool, Symbol> ToggleMuteIcon = new(v => v switch
    {
        true => Symbol.Speaker0,
        false => Symbol.SpeakerMute,
    });

    public static readonly FuncValueConverter<bool, string> ToggleMuteHeader = new(v => v switch
    {
        true => "Un_mute",
        false => "_Mute",
    });
}
