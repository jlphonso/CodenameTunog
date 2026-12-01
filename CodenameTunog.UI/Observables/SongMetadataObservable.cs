using System.IO;
using Avalonia.Media.Imaging;
using CodenameTunog.Core.Index;

namespace CodenameTunog.UI.Observables;

public sealed class SongMetadataObservable(SongMetadata meta)
{
    public string Title => meta.Title;
    public string Artist => meta.Artist;
    public int? Year => meta.RecordingYear;
    public int Duration => meta.Duration;
    public Bitmap? Cover { get; } = meta.CoverPicture is null ? null : new Bitmap(new MemoryStream(meta.CoverPicture));
}
