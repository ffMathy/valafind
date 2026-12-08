using Valafind.Core.Abstractions;

namespace Valafind.Core.Indexing;

/// <summary>
/// The order in which files are indexed: documents first (text, office files, PDFs, mail, code, … and everything else
/// that is cheap to index), then pictures, then audio, then video. Media cost far more to embed and are searched for
/// less often, so the documents are always searchable first.
/// </summary>
public static class IndexOrder
{
    public const int Documents = 0;
    public const int Images = 1;
    public const int Audio = 2;
    public const int Videos = 3;

    public static int Rank(FileKind kind) => kind switch
    {
        FileKind.Image => Images,
        FileKind.Audio => Audio,
        FileKind.Video => Videos,
        _ => Documents,
    };

    public static int Rank(string path) => Rank(FileKinds.Classify(path));
}

/// <summary>Files waiting for their kind's turn (see <see cref="IndexOrder"/>), one queue per kind, without duplicates.
/// Each file remembers whether the running walk counts it (it was found by the walk) or not (a watcher reported it):
/// only the walk's own files may count towards the walk's done, or done would pass the total the walk found.
/// Used by the indexing worker only (single thread).</summary>
internal sealed class DeferredFiles(IEqualityComparer<string> comparer)
{
    private readonly LinkedList<Entry>[] _queues = [new(), new(), new(), new()];
    private readonly Dictionary<string, Entry> _queued = new(comparer);

    public int Count => _queued.Count;

    /// <summary>Queues <paramref name="path"/> once. <paramref name="countedByWalk"/>: the walk found it and counts it
    /// done when it is handled. A file a watcher queued first that the walk then finds becomes the walk's, so the walk
    /// still counts it; a watcher report of a file the walk queued changes nothing.</summary>
    public void Add(int rank, string path, IndexPhase phase, bool countedByWalk = false)
    {
        if (_queued.TryGetValue(path, out var existing))
        {
            if (countedByWalk && !existing.CountedByWalk)
            {
                existing.CountedByWalk = true;
                existing.Phase = phase;
            }
            return;
        }
        var entry = new Entry(path, phase, countedByWalk);
        _queued.Add(path, entry);
        _queues[rank].AddLast(entry);
    }

    public bool TryTake(int rank, out string path, out IndexPhase phase) => TryTake(rank, out path, out phase, out _);

    public bool TryTake(int rank, out string path, out IndexPhase phase, out bool countedByWalk)
    {
        var queue = _queues[rank];
        if (queue.First is { } first)
        {
            queue.RemoveFirst();
            _queued.Remove(first.Value.Path);
            (path, phase, countedByWalk) = (first.Value.Path, first.Value.Phase, first.Value.CountedByWalk);
            return true;
        }

        path = string.Empty;
        phase = default;
        countedByWalk = false;
        return false;
    }

    /// <summary>Forgets which files the walk counts (a new walk starts; files left from an earlier, cancelled one are
    /// not part of it).</summary>
    public void UncountAll()
    {
        foreach (var entry in _queued.Values)
            entry.CountedByWalk = false;
    }

    private sealed class Entry(string path, IndexPhase phase, bool countedByWalk)
    {
        public string Path { get; } = path;
        public IndexPhase Phase { get; set; } = phase;
        public bool CountedByWalk { get; set; } = countedByWalk;
    }
}
