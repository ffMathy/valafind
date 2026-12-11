using Microsoft.Extensions.Logging.Abstractions;
using Valafind.Core.Abstractions;
using Valafind.Core.Configuration;
using Valafind.Core.Indexing;
using Valafind.Core.Tests.Extraction;
using Xunit;

namespace Valafind.Core.Tests.Indexing;

/// <summary>Outlook data files are indexed message by message: one entry per e-mail, under the data file's path.</summary>
public class OutlookIndexingTests
{
    private static readonly CoordinatorTuning Tuning = CoordinatorTuning.Default with
    {
        Debounce = TimeSpan.FromMilliseconds(100),
        IdlePoll = TimeSpan.FromMilliseconds(200),
        ModelBackoffUnit = TimeSpan.FromMilliseconds(1),
        Throttle = new ThrottleOptions(30, 25, true, TimeSpan.FromMilliseconds(25)),
        Pace = new IndexingPace(maxConcurrency: 1, processorCount: 1),
    };

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static IndexingCoordinator Create(TempTree tree, FakeStore store, FakeModel model)
    {
        var coordinator = new IndexingCoordinator(new FakeDiscovery([tree.Root], [], []), new FakeReader(), new FakeChunker(500), model, store,
            new FakeMonitor(), new ValafindSettings(), NullLogger<IndexingCoordinator>.Instance, null, Tuning);
        coordinator.OverrideThrottle(TimeSpan.FromMinutes(5));
        return coordinator;
    }

    private static List<string> Messages(FakeStore store, string dataFile)
    {
        lock (store)
            return [.. store.Files.Keys.Where(p => MailItemPath.DataFileOf(p) == dataFile).Order(StringComparer.Ordinal)];
    }

    [Fact]
    public async Task Every_email_becomes_its_own_entry_titled_by_its_subject()
    {
        using var tree = new TempTree();
        var ost = OutlookDataFileTests.ExampleOst(tree.P("AppData/Local/Microsoft/Outlook"));
        var store = new FakeStore();
        var model = new FakeModel();
        await using var coordinator = Create(tree, store, model);

        Assert.True(coordinator.ProcessFile(ost, IndexPhase.All, Ct));

        var messages = Messages(store, ost);
        Assert.Equal(3, messages.Count);
        var sent = messages.Select(store.Get).Single(m => m.Entry.Title == "Test 2");
        Assert.Equal(FileKind.Mail, sent.Entry.Kind);
        Assert.Equal(["Sent Items"], MailItemPath.FoldersOf(sent.Entry.Path));
        Assert.StartsWith("Subject: Test 2", sent.Chunks[0].Text, StringComparison.Ordinal);
        Assert.Equal(2, messages.Count(p => store.Get(p).Entry.Title == "Microsoft Outlook Test Message"));
        // The data file itself is indexed too (by name), after its messages: that marks it done.
        Assert.True(store.Contains(ost));
        Assert.Null(store.Get(ost).Entry.Title);
        Assert.Contains(model.Calls.SelectMany(c => c), d => d.Title == "Test 2");
    }

    [Fact]
    public async Task A_changed_data_file_only_embeds_messages_that_are_new_or_changed_and_drops_the_ones_that_left()
    {
        using var tree = new TempTree();
        var ost = OutlookDataFileTests.ExampleOst(tree.P("mail"));
        var store = new FakeStore();
        var model = new FakeModel();
        await using var coordinator = Create(tree, store, model);
        Assert.True(coordinator.ProcessFile(ost, IndexPhase.All, Ct));

        var gone = MailItemPath.Compose(ost, ["Inbox"], "00000000deadbeef");
        store.UpsertFile(new FileEntry(gone, 10, DateTimeOffset.UnixEpoch, FileKind.Mail, IndexPhase.All, Title: "moved away"), []);
        var changed = Messages(store, ost).First(p => p != gone);
        var (entry, chunks) = store.Get(changed);
        store.UpsertFile(entry with { Size = entry.Size + 1 }, chunks);
        File.SetLastWriteTimeUtc(ost, DateTime.UtcNow.AddMinutes(1));
        var callsBefore = model.Calls.Count;
        lock (store)
            store.Log.Clear();

        Assert.True(coordinator.ProcessFile(ost, IndexPhase.Incremental, Ct));

        var log = store.Snapshot();
        Assert.Equal([changed, ost], log.Where(l => l.Op == "upsert").Select(l => l.Path));
        Assert.Equal([gone], log.Where(l => l.Op == "remove").Select(l => l.Path));
        Assert.Equal(3, Messages(store, ost).Count);
        Assert.Equal(2, model.Calls.Count - callsBefore); // the changed message and the file's name
    }

    [Fact]
    public async Task A_deleted_data_file_takes_its_messages_with_it()
    {
        using var tree = new TempTree();
        var ost = OutlookDataFileTests.ExampleOst(tree.P("mail"), "archive.pst");
        var store = new FakeStore();
        await using var coordinator = Create(tree, store, new FakeModel());
        Assert.True(coordinator.ProcessFile(ost, IndexPhase.All, Ct));
        Assert.Equal(3, Messages(store, ost).Count);

        File.Delete(ost);
        coordinator.ProcessFile(ost, IndexPhase.Incremental, Ct);

        Assert.Empty(Messages(store, ost));
        Assert.False(store.Contains(ost));
    }

    [Fact]
    public async Task A_data_file_in_use_is_left_as_it_is_and_tried_again()
    {
        using var tree = new TempTree();
        var ost = OutlookDataFileTests.ExampleOst(tree.P("mail"));
        var store = new FakeStore();
        await using var coordinator = Create(tree, store, new FakeModel());

        using (new FileStream(ost, FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            Assert.False(coordinator.ProcessFile(ost, IndexPhase.All, Ct));

        Assert.Empty(store.Files);
        Assert.True(coordinator.ProcessFile(ost, IndexPhase.All, Ct));
        Assert.Equal(3, Messages(store, ost).Count);
    }

    [Fact]
    public async Task A_pst_that_outlook_cannot_have_written_is_indexed_by_name()
    {
        using var tree = new TempTree();
        var fake = tree.File("notes.pst", "plain text, not an Outlook data file");
        var store = new FakeStore();
        await using var coordinator = Create(tree, store, new FakeModel());

        Assert.True(coordinator.ProcessFile(fake, IndexPhase.All, Ct));

        Assert.True(store.Contains(fake));
        Assert.Empty(Messages(store, fake));
    }
}
