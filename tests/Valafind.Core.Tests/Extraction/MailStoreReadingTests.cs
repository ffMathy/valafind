using System.Text;
using MimeKit;
using Valafind.Core.Abstractions;
using Valafind.Core.Extraction;
using Xunit;

namespace Valafind.Core.Tests.Extraction;

/// <summary>Reading the messages mail apps keep on disk (see <c>MailStores</c>).</summary>
public sealed class MailStoreReadingTests : IDisposable
{
    private readonly ExtractionFixtures _fx = new();
    private readonly DocumentReader _reader = new();

    public void Dispose() => _fx.Dispose();

    private static CancellationToken Ct => TestContext.Current.CancellationToken;

    private static byte[] Bytes(MimeMessage message)
    {
        using var memory = new MemoryStream();
        message.WriteTo(memory);
        return memory.ToArray();
    }

    private string Write(string relative, byte[] bytes)
    {
        var path = _fx.PathOf(relative.Replace('/', Path.DirectorySeparatorChar));
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllBytes(path, bytes);
        return path;
    }

    private async Task<ExtractedText> ReadOk(string path)
    {
        var result = await _reader.ReadAsync(path, Ct);
        Assert.NotNull(result);
        return result;
    }

    private static byte[] Mailbox(params (MimeMessage Message, string? MozillaStatus)[] messages)
    {
        using var memory = new MemoryStream();
        foreach (var (message, status) in messages)
        {
            memory.Write("From - Fri May  1 10:30:00 2026\n"u8);
            if (status is not null)
                message.Headers.Add("X-Mozilla-Status", status);
            message.WriteTo(memory);
            memory.Write("\n"u8);
        }
        return memory.ToArray();
    }

    [Fact]
    public async Task AppleMail_Emlx_IsReadWithoutItsLengthLineAndPropertyList()
    {
        var message = Bytes(ExtractionFixtures.CreateMessage("Dentist appointment", "Your cleaning is booked for Tuesday."));
        var plist = "<?xml version=\"1.0\"?><plist><dict><key>flags</key><integer>8590195713</integer></dict></plist>";
        var bytes = Encoding.ASCII.GetBytes(message.Length + "        \n").Concat(message).Concat(Encoding.ASCII.GetBytes(plist)).ToArray();
        var path = Write("Library/Mail/V10/A/INBOX.mbox/B/Data/1/Messages/4711.emlx", bytes);

        var result = await ReadOk(path);
        Assert.Equal(FileKind.Mail, result.Kind);
        Assert.StartsWith("Subject: Dentist appointment\n", result.Text, StringComparison.Ordinal);
        Assert.EndsWith("Your cleaning is booked for Tuesday.", result.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("plist", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task OutlookForMac_MessageSource_SkipsABinaryPrefix()
    {
        var message = Bytes(ExtractionFixtures.CreateMessage("Quarterly budget", "Marketing gets a bigger share this time."));
        byte[] prefix = [0x4D, 0x53, 0x72, 0x63, 0x01, 0x00, 0x00, 0x00, 0x9A, 0x02, 0x00, 0x00];
        var path = Write("Library/Group Containers/UBF8T346G9.Office/Outlook/Outlook 15 Profiles/Main Profile/Data/Message Sources/0/1A2B.olk15MsgSource",
            [.. prefix, .. message]);

        var result = await ReadOk(path);
        Assert.Equal(FileKind.Mail, result.Kind);
        Assert.StartsWith("Subject: Quarterly budget\n", result.Text, StringComparison.Ordinal);
        Assert.Contains("bigger share", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Maildir_MessageWithoutExtension_IsReadAsMail()
    {
        var path = Write(".local/share/evolution/mail/local/cur/1700000000.12.host:2,S",
            Bytes(ExtractionFixtures.CreateMessage("Fence", "We should paint the fence green.")));
        var result = await ReadOk(path);
        Assert.Equal(FileKind.Mail, result.Kind);
        Assert.Contains("paint the fence green", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Thunderbird_Mailbox_IsReadNewestFirst_WithoutDeletedMessages()
    {
        var path = Write(".thunderbird/p/ImapMail/host/INBOX", Mailbox(
            (ExtractionFixtures.CreateMessage("Oldest", "First message"), "0001"),
            (ExtractionFixtures.CreateMessage("Deleted", "Thrown away"), "0009"),
            (ExtractionFixtures.CreateMessage("Newest", "Last message"), null)));

        var result = await ReadOk(path);
        Assert.Equal(FileKind.Mail, result.Kind);
        Assert.StartsWith("Subject: Newest\n", result.Text, StringComparison.Ordinal);
        Assert.True(result.Text.IndexOf("Last message", StringComparison.Ordinal) < result.Text.IndexOf("First message", StringComparison.Ordinal));
        Assert.DoesNotContain("Thrown away", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Thunderbird_Mailbox_LargerThanTheFileLimit_IsReadFromItsEnd()
    {
        var reader = new DocumentReader(DocumentReader.CreateDefaultExtractors(), new ExtractionLimits(MaxFileBytes: 64 * 1024));
        var filler = new string('x', 900);
        var messages = Enumerable.Range(0, 200)
            .Select(i => (ExtractionFixtures.CreateMessage($"Note {i}", filler), (string?)null))
            .Append((ExtractionFixtures.CreateMessage("Chess tournament", "It starts at noon."), null))
            .ToArray();
        var path = Write(".thunderbird/p/Mail/Local Folders/Inbox", Mailbox(messages));
        Assert.True(new FileInfo(path).Length > 64 * 1024);

        var result = await reader.ReadAsync(path, Ct);
        Assert.NotNull(result);
        Assert.StartsWith("Subject: Chess tournament\n", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Thunderbird_Mailbox_ReadsOnlyItsLastPart()
    {
        // The window starts mid-message: reading begins at the first message that starts inside it.
        var big = new string('y', MailExtractor.MailboxTailBytes);
        var path = Write(".thunderbird/p/Mail/Local Folders/Archive", Mailbox(
            (ExtractionFixtures.CreateMessage("Ancient", "Never read " + big), null),
            (ExtractionFixtures.CreateMessage("Recent", "Read this one"), null)));

        var result = await ReadOk(path);
        Assert.StartsWith("Subject: Recent\n", result.Text, StringComparison.Ordinal);
        Assert.DoesNotContain("Ancient", result.Text, StringComparison.Ordinal);
    }

    [Fact]
    public void FirstMessageStart_NeedsALineBreakUnlessAtTheStartOfTheFile()
    {
        Assert.Equal(0, MailExtractor.FirstMessageStart("From a\nx"u8, atFileStart: true));
        Assert.Equal(7, MailExtractor.FirstMessageStart("From a\nFrom b"u8, atFileStart: false));
        Assert.Equal(-1, MailExtractor.FirstMessageStart("body text only"u8, atFileStart: false));
    }

    [Fact]
    public async Task AnOrdinaryFolderNamedNew_IsNotTakenForMail()
    {
        var path = Write("Documents/new/notes", Encoding.UTF8.GetBytes("Shopping: eggs, milk"));
        var result = await _reader.ReadAsync(path, Ct);
        Assert.NotEqual(FileKind.Mail, result?.Kind);
    }
}
