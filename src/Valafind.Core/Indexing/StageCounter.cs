using System.Globalization;
using Valafind.Core.Abstractions;

namespace Valafind.Core.Indexing;

/// <summary>A pass's progress per stage (one per <see cref="IndexOrder"/> rank): files done and found, and of those the
/// online-only files handed to the cloud lane. Updated from any thread.</summary>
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

    /// <summary>A finished pass: every stage done at these totals, nothing left for the cloud.</summary>
    public void SetComplete(IReadOnlyList<long> totals)
    {
        for (var i = 0; i < Stages; i++)
        {
            var total = i < totals.Count ? totals[i] : 0;
            Interlocked.Exchange(ref _done[i], total);
            Interlocked.Exchange(ref _total[i], total);
            Interlocked.Exchange(ref _cloudDone[i], 0);
            Interlocked.Exchange(ref _cloudTotal[i], 0);
        }
    }

    public void Found(int rank) => Interlocked.Increment(ref _total[rank]);

    /// <summary>A file to count when it is done: <see cref="Ticket.Cloud"/> when it goes to the cloud lane,
    /// <see cref="Ticket.Done"/> once it is handled.</summary>
    public Ticket For(int rank) => new(this, rank);

    public IReadOnlyList<StageProgress> Snapshot()
    {
        var stages = new StageProgress[Stages];
        for (var i = 0; i < Stages; i++)
        {
            stages[i] = new StageProgress(Interlocked.Read(ref _done[i]), Interlocked.Read(ref _total[i]),
                Interlocked.Read(ref _cloudDone[i]), Interlocked.Read(ref _cloudTotal[i]));
        }
        return stages;
    }

    /// <summary>"12,3,0,1": the totals per stage, as stored with a finished pass.</summary>
    public static string Format(IReadOnlyList<long> totals) =>
        string.Join(",", totals.Select(t => t.ToString(CultureInfo.InvariantCulture)));

    /// <summary>The totals <see cref="Format"/> wrote, or none when <paramref name="text"/> is missing or not four numbers.</summary>
    public static long[]? Parse(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return null;
        var parts = text.Split(',');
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

    internal sealed class Ticket(StageCounter counter, int rank)
    {
        private int _cloud;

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
