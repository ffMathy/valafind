using Valafind.Core.Configuration;
using Valafind.Core.Indexing;
using Xunit;

namespace Valafind.Core.Tests.Indexing;

public class MailStoresTests
{
    private sealed class Disk(params string[] files) : IExclusionProbe
    {
        public bool FileExists(string path) => files.Contains(path);

        public bool ContainsFile(string directory, IReadOnlyList<string> namesOrExtensions) => false;
    }

    private static ExclusionRules Linux(IExclusionProbe? probe = null, string[]? roots = null, string[]? excludes = null) =>
        new(PathFlavor.Linux, "/home/u", roots ?? ["/home/u"], "/home/u/.local/share/valafind", excludes ?? [], probe);

    private static ExclusionRules Mac() =>
        new(PathFlavor.MacOS, "/Users/u", ["/Users/u"], null, [], new Disk());

    private static ExclusionRules Windows() =>
        new(PathFlavor.Windows, @"C:\Users\U", [@"C:\Users\U"], null, [], new Disk());

    private const string Tb = "/home/u/.thunderbird/abc.default-release";

    [Theory]
    [InlineData(Tb + "/ImapMail/imap.example.com/INBOX", false)] // a mailbox next to its summary
    [InlineData(Tb + "/Mail/Local Folders/Inbox.sbd/Work", false)]
    [InlineData(Tb + "/Mail/Local Folders/Drafts", true)] // no summary file: not taken for a mailbox
    [InlineData(Tb + "/ImapMail/imap.example.com/INBOX.msf", true)]
    [InlineData(Tb + "/ImapMail/imap.example.com/msgFilterRules.dat", true)]
    [InlineData(Tb + "/prefs.js", true)]
    [InlineData(Tb + "/places.sqlite", true)]
    [InlineData(Tb + "/Mail/Local Folders/Archive/cur/1700000000.M1P2.host:2,S", false)] // Thunderbird set up with Maildir
    [InlineData("/home/u/.local/share/evolution/mail/local/.Drafts/cur/1700000000.12.host:2,S", false)]
    [InlineData("/home/u/.local/share/evolution/mail/local/folders.db", true)]
    [InlineData("/home/u/.cache/evolution/mail/1a2b/folders/INBOX/cur/ab/1234", false)]
    [InlineData("/home/u/.cache/evolution/mail/1a2b/folders/INBOX/tmp/1234", true)]
    [InlineData("/home/u/.cache/evolution/addressbook/x/cur/1", true)] // only the mail store is let in
    [InlineData("/home/u/.local/share/local-mail/inbox/new/1700000000.R1.host", false)]
    [InlineData("/home/u/.local/share/local-mail/inbox/.inbox.index", true)]
    [InlineData("/home/u/.local/share/notes/cur/a.txt", true)]
    [InlineData("/home/u/snap/thunderbird/common/.thunderbird/p/Mail/Local Folders/Inbox", false)]
    [InlineData("/home/u/.var/app/org.mozilla.Thunderbird/.thunderbird/p/ImapMail/host/INBOX", false)]
    public void LinuxMailStores(string path, bool excluded)
    {
        var disk = new Disk(
            Tb + "/ImapMail/imap.example.com/INBOX.msf",
            Tb + "/Mail/Local Folders/Inbox.sbd/Work.msf",
            "/home/u/snap/thunderbird/common/.thunderbird/p/Mail/Local Folders/Inbox.msf",
            "/home/u/.var/app/org.mozilla.Thunderbird/.thunderbird/p/ImapMail/host/INBOX.msf");
        Assert.Equal(excluded, Linux(disk).IsExcluded(path, isDirectory: false));
    }

    [Fact]
    public void EveryFolderOfAStoreIsWalked_DotFoldersIncluded()
    {
        var rules = Linux(new Disk());
        Assert.False(rules.IsExcludedDirectory("/home/u/.thunderbird", "/home/u"));
        Assert.False(rules.IsExcludedDirectory("/home/u/.local/share/evolution/mail/local/.Drafts", "/home/u/.local/share/evolution/mail/local"));
        Assert.True(rules.IsExcludedDirectory("/home/u/.local", "/home/u"));
        Assert.Contains("/home/u/.local/share/evolution/mail", rules.AllowedPrefixes);
    }

    [Fact]
    public void TheWatchersLetEveryPathOfAStoreThrough()
    {
        var rules = Linux();
        Assert.False(rules.IsExcludedByNameOnly(Tb + "/ImapMail/imap.example.com/INBOX"));
        Assert.False(rules.IsExcludedByNameOnly("/home/u/.local/share/evolution/mail/local/cur"));
        Assert.True(rules.IsExcludedByNameOnly("/home/u/.local/share/evolution/calendar/a.ics"));
    }

    [Fact]
    public void TheWatchersFollowTheWayToAStore_AndNothingElseInASkippedFolder()
    {
        var rules = Linux(new Disk());
        Assert.False(rules.IsExcludedFromWatch("/home/u/.local", "/home/u"));
        Assert.False(rules.IsExcludedFromWatch("/home/u/.local/share", "/home/u/.local"));
        Assert.False(rules.IsExcludedFromWatch("/home/u/.local/share/evolution", "/home/u/.local/share"));
        Assert.False(rules.IsExcludedFromWatch("/home/u/.local/share/evolution/mail", "/home/u/.local/share/evolution"));
        Assert.False(rules.IsExcludedFromWatch("/home/u/.local/share/evolution/mail/local/.Drafts", "/home/u/.local/share/evolution/mail/local"));
        Assert.True(rules.IsExcludedFromWatch("/home/u/.local/share/applications", "/home/u/.local/share"));
        Assert.True(rules.IsExcludedFromWatch("/home/u/.local/share/evolution/calendar", "/home/u/.local/share/evolution"));
        Assert.True(rules.IsExcludedFromWatch("/home/u/.config", "/home/u"));
        Assert.True(rules.IsExcludedFromWatch("/home/u/code/node_modules", "/home/u/code"));
        Assert.False(rules.IsExcludedFromWatch("/home/u/snap", "/home/u"));
        Assert.False(rules.IsExcludedFromWatch("/home/u/snap/firefox", "/home/u/snap")); // not skipped: the usual rules
        Assert.False(rules.IsExcludedByNameOnly("/home/u/.local/share/evolution"));
    }

    [Fact]
    public void AStoreOutsideTheIndexedFoldersIsNotRead()
    {
        var rules = Linux(new Disk(Tb + "/Mail/Local Folders/Inbox.msf"), roots: ["/home/u/Documents"]);
        Assert.True(rules.IsExcluded(Tb + "/Mail/Local Folders/Inbox", isDirectory: false));
        Assert.DoesNotContain(rules.AllowedPrefixes, p => p.Contains("thunderbird", StringComparison.Ordinal));
    }

    [Fact]
    public void TheUsersOwnExcludesStillApplyInsideAStore()
    {
        var rules = Linux(new Disk(Tb + "/ImapMail/host/INBOX.msf"), excludes: ["ImapMail"]);
        Assert.True(rules.IsExcluded(Tb + "/ImapMail/host/INBOX", isDirectory: false));
    }

    [Theory]
    [InlineData("/Users/u/Library/Mail/V10/1A2B/INBOX.mbox/3C4D/Data/1/2/Messages/12345.emlx", false)]
    [InlineData("/Users/u/Library/Mail/V10/1A2B/INBOX.mbox/3C4D/Data/1/2/Messages/12345.partial.emlx", false)]
    [InlineData("/Users/u/Library/Mail/V10/MailData/Envelope Index", true)]
    [InlineData("/Users/u/Library/Mail/V10/1A2B/INBOX.mbox/Info.plist", true)]
    [InlineData("/Users/u/Library/Group Containers/UBF8T346G9.Office/Outlook/Outlook 15 Profiles/Main Profile/Data/Message Sources/0/A1B2.olk15MsgSource", false)]
    [InlineData("/Users/u/Library/Group Containers/UBF8T346G9.Office/Outlook/Outlook 15 Profiles/Main Profile/Data/Messages/0/A1B2.olk15Message", true)]
    [InlineData("/Users/u/Library/Group Containers/UBF8T346G9.Office/Word/a.txt", true)]
    [InlineData("/Users/u/Library/Caches/a.txt", true)]
    public void MacMailStores(string path, bool excluded) =>
        Assert.Equal(excluded, Mac().IsExcluded(path, isDirectory: false));

    [Fact]
    public void MacMailIsLetIntoTheLibrary()
    {
        var rules = Mac();
        Assert.Contains("/Users/u/Library/Mail", rules.AllowedPrefixes);
        Assert.False(rules.IsExcludedDirectory("/Users/u/Library/Mail/V10/1A2B/INBOX.mbox", "/Users/u/Library/Mail/V10/1A2B"));
    }

    [Theory]
    [InlineData(@"C:\Users\U\AppData\Roaming\Thunderbird\Profiles\p\ImapMail\host\INBOX", true)] // no summary on this disk
    [InlineData(@"C:\Users\U\AppData\Roaming\Thunderbird\Profiles\p\ImapMail\host\INBOX.msf", true)]
    [InlineData(@"C:\Users\U\AppData\Local\Microsoft\Outlook\me@example.com.ost", false)] // classic Outlook's data files
    [InlineData(@"C:\Users\U\AppData\Local\Microsoft\Outlook\archive.pst", false)]
    [InlineData(@"C:\Users\U\AppData\Local\Microsoft\Outlook\Offline Address Books\a\udetails.oab", true)]
    [InlineData(@"C:\Users\U\AppData\Local\Microsoft\Outlook\RoamCache\Stream_Autocomplete_0.dat", true)]
    [InlineData(@"C:\Users\U\AppData\Local\Microsoft\Outlook\sub\other.ost", true)]
    public void WindowsMailStores(string path, bool excluded) =>
        Assert.Equal(excluded, Windows().IsExcluded(path, isDirectory: false));

    [Fact]
    public void WindowsThunderbirdIsLetIntoAppData()
    {
        var rules = new ExclusionRules(PathFlavor.Windows, @"C:\Users\U", [@"C:\Users\U"], null, [],
            new Disk(@"C:\Users\U\AppData\Roaming\Thunderbird\Profiles\p\ImapMail\host\INBOX.msf"));
        Assert.False(rules.IsExcluded(@"C:\Users\U\AppData\Roaming\Thunderbird\Profiles\p\ImapMail\host\INBOX", isDirectory: false));
    }

    [Theory]
    [InlineData("/home/u/.thunderbird/p/ImapMail/host/INBOX", MailFileKind.Mailbox)]
    [InlineData("/home/u/.local/share/evolution/mail/local/cur/1", MailFileKind.Message)]
    [InlineData("/Users/u/Library/Mail/V10/a/INBOX.mbox/b/Data/Messages/1.emlx", MailFileKind.Emlx)]
    [InlineData(@"C:\Users\U\AppData\Roaming\Thunderbird\Profiles\p\Mail\Local Folders\Inbox", MailFileKind.Mailbox)]
    [InlineData(@"C:\Users\U\AppData\Local\Microsoft\Outlook\me@example.com.ost", MailFileKind.DataFile)]
    [InlineData("/home/u/Documents/new/notes.txt", null)]
    [InlineData("/home/u/Documents/Mail/Inbox", null)]
    public void KindOfAFileFromItsPathAlone(string path, MailFileKind? kind) =>
        Assert.Equal(kind, MailStores.KindOf(path));

    [Fact]
    public void TheWalkFindsMessagesInHiddenMailFolders()
    {
        if (!OperatingSystem.IsLinux())
            return;
        using var tree = new TempTree();
        var home = tree.Dir("home");
        tree.File("home/.thunderbird/p.default/ImapMail/host/INBOX", "From - Mon\nSubject: hi\n\nbody\n");
        tree.File("home/.thunderbird/p.default/ImapMail/host/INBOX.msf", "// mork");
        tree.File("home/.thunderbird/p.default/prefs.js", "user_pref();");
        tree.File("home/.local/share/evolution/mail/local/.Work/cur/1700000000.1.host:2,S", "Subject: hi\n\nbody\n");
        tree.File("home/.local/share/evolution/mail/local/folders.db", "x");
        tree.File("home/.local/share/other/notes.txt", "x");
        tree.File("home/Documents/a.txt", "x");

        var discovery = new UserFileDiscovery(new ValafindSettings(), home, tree.P("data"), TimeProvider.System, _ => null);
        var found = discovery.EnumerateAllFiles(TestContext.Current.CancellationToken)
            .Select(p => Path.GetRelativePath(home, p).Replace('\\', '/'))
            .Order(StringComparer.Ordinal)
            .ToArray();

        Assert.Equal(
            [
                ".local/share/evolution/mail/local/.Work/cur/1700000000.1.host:2,S",
                ".thunderbird/p.default/ImapMail/host/INBOX",
                "Documents/a.txt",
            ],
            found);
        Assert.Equal(
            [".local/share/evolution/mail/local/.Work/cur/1700000000.1.host:2,S"],
            discovery.EnumerateUnder(tree.P("home/.local/share/evolution"), TestContext.Current.CancellationToken)
                .Select(p => Path.GetRelativePath(home, p).Replace('\\', '/')));
        Assert.False(discovery.IsExcluded(tree.P("home/.local/share")));
        Assert.True(discovery.IsExcluded(tree.P("home/.local/share/other")));
    }
}
