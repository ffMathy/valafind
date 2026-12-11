using Microsoft.Data.Sqlite;
using Valafind.Core.Abstractions;
using Valafind.Core.Indexing;
using Xunit;
using static Valafind.Core.Tests.Storage.Entries;
using static Valafind.Core.Tests.TestPaths;

namespace Valafind.Core.Tests.Storage;

/// <summary>Entries that are not files of their own carry a title that results show (schema 3).</summary>
public sealed class EntryTitleStoreTests : IDisposable
{
    private const int Dims = 8;
    private readonly TempDatabase _db = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public void A_title_comes_back_with_its_hits_and_a_file_has_none()
    {
        using var store = _db.OpenStore();
        var message = MailItemPath.Compose(P("/home/a/me.pst"), ["Inbox"], "0123456789abcdef");
        store.UpsertFile(File(message, FileKind.Mail) with { Title = "Quarterly figures" }, [Chunk(0, Vectors.Axis(Dims, 0), "Subject: Quarterly figures")]);
        store.UpsertFile(File(P("/home/a/notes.txt"), FileKind.Text), [Chunk(0, Vectors.Axis(Dims, 1), "notes")]);

        var hits = store.Search(Vectors.Axis(Dims, 0), SearchFilter.None, 10);

        Assert.Equal("Quarterly figures", hits.Single(h => h.Path == message).Title);
        Assert.Null(hits.Single(h => h.Path == P("/home/a/notes.txt")).Title);
        Assert.Contains(store.GetIndexedPaths(P("/home/a/me.pst"), null, 10), p => p.Path == message);
        Assert.Equal(1, store.RemoveUnder(P("/home/a/me.pst") + Path.DirectorySeparatorChar));
    }

    [Fact]
    public void A_schema_two_database_gains_the_column_and_keeps_its_files()
    {
        using (var store = _db.OpenStore())
            store.UpsertFile(File(P("/f/a")), [Chunk(0, Vectors.Axis(Dims, 0))]);

        using (var conn = new SqliteConnection($"Data Source={_db.Path};Pooling=False"))
        {
            conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "ALTER TABLE files DROP COLUMN title; UPDATE meta SET value = '2' WHERE key = 'schema_version';";
            cmd.ExecuteNonQuery();
        }

        using (var store = _db.OpenStore())
        {
            Assert.NotNull(store.GetEntry(P("/f/a")));
            store.UpsertFile(File(P("/f/b")) with { Title = "b" }, [Chunk(0, Vectors.Axis(Dims, 1))]);
            Assert.Equal("b", store.Search(Vectors.Axis(Dims, 1), SearchFilter.None, 1).Single().Title);
        }
    }
}
