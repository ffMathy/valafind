using System.Globalization;
using Valafind.Core.Abstractions;

namespace Valafind.Core.Indexing;

/// <summary>A pass's progress per stage (one per <see cref="IndexOrder"/> rank): files done and found, and of those the
/// cloud files (in a cloud folder, or online-only and handed to the cloud lane). Updated from any thread.</summary>
internal sealed class StageCounter
{
    private const int Stages = IndexOrder.Videos + 1;
    private readonly long[] _done = new long[Stages];
    private readonly long[] _total = new long[Stages];
    private readonly long[] _cloudDone = new long[Stages];
    private readonly long[] _cloudTotal = new long[Stages];

    /// <summary>Back to nothing found.</summary>
    public void Reset()
    {
        for (var i = 0; i < Stages; i++)
        {
            Interlocked.Exchange(ref _done[i], 0);
            Interlocked.Exchange(ref _total[i], 0);
            Interlocked.Exchange(ref _cloudDone[i], 0);
            Interlocked.Exchange(ref _cloudTotal[i], 0);
        }
    }

    /// <summary>A finished pass: every stage done at these totals, its cloud files too.</summary>
    public void SetComplete(IReadOnlyList<long> totals, IReadOnlyList<long>? cloudTotals = null)
    {
        for (var i = 0; i < Stages; i++)
        {
            var total = i < totals.Count ? totals[i] : 0;
            var cloud = cloudTotals is not null && i < cloudTotals.Count ? Math.Min(cloudTotals[i], total) : 0;
            Interlocked.Exchange(ref _done[i], total);
            Interlocked.Exchange(ref _total[i], total);
            Interlocked.Exchange(ref _cloudDone[i], cloud);
            Interlocked.Exchange(ref _cloudTotal[i], cloud);
        }
    }

    /// <summary>A file found; <paramref name="cloud"/> when a cloud folder holds it.</summary>
    public void Found(int rank, bool cloud = false)
    {
        Interlocked.Increment(ref _total[rank]);
        if (cloud)
            Interlocked.Increment(ref _cloudTotal[rank]);
    }

    /// <summary>A file to count when it is done: <see cref="Ticket.Cloud"/> when it goes to the cloud lane,
    /// <see cref="Ticket.Done"/> once it is handled. <paramref name="cloud"/>: it was found as a cloud file
    /// (<see cref="Found"/> counted it already).</summary>
    public Ticket For(int rank, bool cloud = false) => new(this, rank, cloud);

    public IReadOnlyList<StageProgress> Snapshot()
    {
        var stages = new StageProgress[Stages];
        for (var i = 0; i < Stages; i++)
        {
            // Done never reads above total (a file can be done a moment before its finding is counted).
            var total = Interlocked.Read(ref _total[i]);
            var cloudTotal = Interlocked.Read(ref _cloudTotal[i]);
            stages[i] = new StageProgress(Math.Min(Interlocked.Read(ref _done[i]), total), total,
                Math.Min(Interlocked.Read(ref _cloudDone[i]), cloudTotal), cloudTotal);
        }
        return stages;
    }

    /// <summary>"12,3,0,1": the totals per stage, as stored with a finished pass; with <paramref name="cloudTotals"/>,
    /// "12,3,0,1;4,0,0,0".</summary>
    public static string Format(IReadOnlyList<long> totals, IReadOnlyList<long>? cloudTotals = null) =>
        string.Join(",", totals.Select(t => t.ToString(CultureInfo.InvariantCulture)))
        + (cloudTotals is null ? "" : ";" + string.Join(",", cloudTotals.Select(t => t.ToString(CultureInfo.InvariantCulture))));

    /// <summary>The totals <see cref="Format"/> wrote, or none when <paramref name="text"/> is missing or not four numbers.</summary>
    public static long[]? Parse(string? text) => ParsePart(text, 0);

    /// <summary>The cloud totals <see cref="Format"/> wrote, or none when it wrote none (before cloud folders were counted).</summary>
    public static long[]? ParseCloud(string? text) => ParsePart(text, 1);

    private static long[]? ParsePart(string? text, int part)
    {
        if (string.IsNullOrEmpty(text))
            return null;
        var halves = text.Split(';');
        if (part >= halves.Length || halves.Length > 2)
            return null;
        var parts = halves[part].Split(',');
        if (parts.Length != Stages)
            return null;
        var totals = new long[Stages];
        for (var i = 0; i < Stages; i++)
        {
            if (!long.TryParse(parts[i], NumberStyles.None, CultureInfo.InvariantCulture, out totals[i]))
                return null;
        }
        return totals;
    }

    internal sealed class Ticket(StageCounter counter, int rank, bool cloud)
    {
        private int _cloud = cloud ? 1 : 0;

        public void Cloud()
        {
            if (Interlocked.Exchange(ref _cloud, 1) == 0)
                Interlocked.Increment(ref counter._cloudTotal[rank]);
        }

        public void Done()
        {
            Interlocked.Increment(ref counter._done[rank]);
            if (Volatile.Read(ref _cloud) == 1)
                Interlocked.Increment(ref counter._cloudDone[rank]);
        }
    }
}
