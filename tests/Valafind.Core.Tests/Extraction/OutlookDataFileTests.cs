using System.IO.Compression;
using Valafind.Core.Extraction;
using Valafind.Core.Indexing;
using Xunit;

namespace Valafind.Core.Tests.Extraction;

/// <summary>Reading the e-mail in Outlook data files (.pst, .ost) and the paths their messages are indexed under.</summary>
public class OutlookDataFileTests
{
    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    /// <summary>Unpacks the Outlook 2013 .ost fixture (three e-mails) into <paramref name="directory"/>.</summary>
    internal static string ExampleOst(string directory, string name = "example-2013.ost")
    {
        var target = Path.Combine(directory, name);
        Directory.CreateDirectory(directory);
        using var source = File.OpenRead(Path.Combine(AppContext.BaseDirectory, "Fixtures", "Outlook", "example-2013.ost.gz"));
        using var gzip = new GZipStream(source, CompressionMode.Decompress);
        using var output = File.Create(target);
        gzip.CopyTo(output);
        return target;
    }

    [Fact]
    public void Lists_every_email_newest_first_with_its_folder()
    {
        using var tree = new Indexing.TempTree();
        using var file = OutlookDataFile.Open(ExampleOst(tree.Root));

        var messages = file.ListMessages(Ct);

        Assert.Equal(3, messages.Count);
        Assert.Equal(["Microsoft Outlook Test Message", "Microsoft Outlook Test Message", "Test 2"], messages.Select(m => m.Subject));
        Assert.True(messages[0].Date > messages[1].Date && messages[1].Date > messages[2].Date);
        Assert.Equal(["Inbox"], messages[0].Folders);
        Assert.Equal(["Sent Items"], messages[2].Folders);
        Assert.Equal(3, messages.Select(m => m.Key).Distinct().Count());
    }

    [Fact]
    public void Keys_stay_the_same_when_the_file_is_read_again()
    {
        using var tree = new Indexing.TempTree();
        var path = ExampleOst(tree.Root);
        string[] first, second;
        using (var file = OutlookDataFile.Open(path))
            first = [.. file.ListMessages(Ct).Select(m => m.Key)];
        using (var file = OutlookDataFile.Open(path))
            second = [.. file.ListMessages(Ct).Select(m => m.Key)];
        Assert.Equal(first, second);
    }

    [Fact]
    public void Reads_a_message_as_headers_then_the_body_as_text()
    {
        using var tree = new Indexing.TempTree();
        using var file = OutlookDataFile.Open(ExampleOst(tree.Root));
        var sent = file.ListMessages(Ct).Single(m => m.Subject == "Test 2");

        var text = file.ReadText(sent, 32_000);

        Assert.StartsWith("Subject: Test 2\nFrom: Bernard Chung\n", text, StringComparison.Ordinal);
        Assert.Contains("Date: 2014-04-09", text, StringComparison.Ordinal);
        Assert.DoesNotContain("<html", text, StringComparison.OrdinalIgnoreCase);
        Assert.True(text.Length < 32_000);
    }

    [Fact]
    public void Turns_a_message_into_a_standalone_email()
    {
        using var tree = new Indexing.TempTree();
        using var file = OutlookDataFile.Open(ExampleOst(tree.Root));
        var message = file.ListMessages(Ct)[0];

        using var mime = file.ToMimeMessage(message);

        Assert.Equal("Microsoft Outlook Test Message", mime.Subject);
        Assert.Equal(message.Date, mime.Date);
        Assert.False(string.IsNullOrEmpty(mime.HtmlBody ?? mime.TextBody));
        Assert.Equal("B9.03.22673.84990935@smtp69.gate.dfw1a.rsapps.net", mime.MessageId);
    }

    [Fact]
    public void A_message_is_found_again_from_its_path_and_written_out_as_an_eml_file()
    {
        using var tree = new Indexing.TempTree();
        var ost = ExampleOst(tree.Root);
        string itemPath;
        using (var file = OutlookDataFile.Open(ost))
        {
            var sent = file.ListMessages(Ct).Single(m => m.Subject == "Test 2");
            itemPath = MailItemPath.Compose(ost, sent.Folders, sent.Key);
        }

        var text = OutlookDataFile.ReadItem(itemPath, (file, message) => file.ReadText(message, 1000), Ct);
        Assert.StartsWith("Subject: Test 2", text, StringComparison.Ordinal);

        var exported = OutlookDataFile.ExportToEml(itemPath, tree.P("opened"), Ct);
        Assert.NotNull(exported);
        Assert.StartsWith("Test 2 (", Path.GetFileName(exported), StringComparison.Ordinal);
        using var mime = MimeKit.MimeMessage.Load(exported);
        Assert.Equal("Test 2", mime.Subject);

        Assert.Null(OutlookDataFile.ReadItem(MailItemPath.Compose(ost, ["Sent Items"], "0000000000000000"), (f, m) => m.Subject, Ct));
        Assert.Null(OutlookDataFile.ReadItem(MailItemPath.Compose(ost, ["Inbox"], MailItemPath.KeyOf(itemPath)!), (f, m) => m.Subject, Ct));
    }

    [Fact]
    public void A_file_that_is_not_a_data_file_is_reported_as_unreadable()
    {
        using var tree = new Indexing.TempTree();
        var path = tree.File("fake.pst", "not an outlook file at all");
        Assert.Throws<InvalidDataException>(() => OutlookDataFile.Open(path));
    }

    [Theory]
    [InlineData("IPM.Note", true)]
    [InlineData("IPM.Note.SMIME", true)]
    [InlineData("IPM.Schedule.Meeting.Request", true)]
    [InlineData("IPM.Contact", false)]
    [InlineData("IPM.Appointment", false)]
    [InlineData("IPM.Microsoft.ScheduleData.FreeBusy", false)]
    [InlineData("", false)]
    public void Only_email_counts(string messageClass, bool mail) => Assert.Equal(mail, OutlookDataFile.IsMail(messageClass));

    [Fact]
    public void Folders_above_the_top_folder_are_not_shown() =>
        Assert.Equal(["Inbox", "Projects"], OutlookDataFile.VisibleFolders(["Root - Mailbox", "IPM_SUBTREE", "Inbox", "Projects"]));

    [Fact]
    public void A_message_path_lies_under_its_data_file()
    {
        var dataFile = TestPaths.P("/home/a/Documents/Outlook Files/me.pst");
        var path = MailItemPath.Compose(dataFile, ["Inbox", "a/b", ".."], "0123456789abcdef");

        Assert.Equal(dataFile + S + "Inbox" + S + "a-b" + S + "_" + S + "#0123456789abcdef", path);
        Assert.Equal(dataFile, MailItemPath.DataFileOf(path));
        Assert.Equal(["Inbox", "a-b", "_"], MailItemPath.FoldersOf(path));
        Assert.Equal("0123456789abcdef", MailItemPath.KeyOf(path));
        Assert.Equal(Path.GetFullPath(path), path);
    }

    [Theory]
    [InlineData("/home/a/me.pst")]
    [InlineData("/home/a/notes/#tag")]
    [InlineData("/home/a/me.pst/readme.txt")]
    public void Other_paths_are_not_messages(string path) => Assert.Null(MailItemPath.DataFileOf(TestPaths.P(path)));

    private static readonly string S = Path.DirectorySeparatorChar.ToString();
}
