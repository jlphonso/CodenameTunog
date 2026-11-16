using CodenameTunog.Core.Index;

namespace CodenameTunog.Core.Audio;

// SINGLETON
public sealed class QueueManager
{
    static readonly QueueManager INSTANCE = new();
    public static QueueManager Get() => INSTANCE;

    public int Position = 0;

    readonly List<SongData> SongList = [];

    public SongData GetCurrentSong() => SongList[Position];

    public SongData? IncrementSong()
    {
        if (SongList.Count < (Position + 1)) return null;

        return SongList[++Position];
    }

    public SongData? DecrementSong()
    {
        if (SongList.Count > (Position - 1)) return null;

        return SongList[--Position];
    }

    public void InsertSong(in SongData song) => SongList.Insert(Position++, song);

    public void RemoveSong(in SongData song) => SongList.Remove(song);
}
