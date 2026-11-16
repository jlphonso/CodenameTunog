namespace CodenameTunog.Core.Index;

public readonly record struct SongData(
    string Path,
    string Title
)
{
    public bool Equals(SongData other) => Path == other.Path;
    public override int GetHashCode() => Path.GetHashCode();
}

// SINGLETON
public sealed class SongIndexManager
{
    static readonly SongIndexManager INSTANCE = new();
    public static SongIndexManager Get() => INSTANCE;


}
