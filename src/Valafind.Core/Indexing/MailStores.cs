namespace Valafind.Core.Indexing;

/// <summary>How a mail app keeps its messages on disk, and so how a file in its store is read.</summary>
public enum MailStoreFormat
{
    /// <summary>Apple Mail: one <c>.emlx</c> file per message (a byte count line, the message, then a property list).</summary>
    AppleMail,

    /// <summary>Outlook for Mac (legacy): one <c>.olk15MsgSource</c> file per message holding its source.</summary>
    OutlookMac,

    /// <summary>Thunderbird: one mailbox file per folder (mbox, no extension, next to its <c>.msf</c> summary), or
    /// Maildir when the account was set up that way.</summary>
    Thunderbird,

    /// <summary>Evolution and KMail: Maildir, one file per message in a <c>cur</c> or <c>new</c> folder.</summary>
    Maildir,

    /// <summary>Classic Outlook for Windows: one data file (.ost for an account, .pst for a local archive) holding every
    /// folder; each message in it is its own result (<see cref="MailItemPath"/>).</summary>
    OutlookWindows,
}

/// <summary>What one file inside a mail store holds.</summary>
public enum MailFileKind
{
    /// <summary>One message (Apple Mail's .emlx, a Maildir file).</summary>
    Message,

    /// <summary>One Apple Mail message: a byte count line, the message, then a property list.</summary>
    Emlx,

    /// <summary>One Outlook for Mac message source; the message may follow a short binary prefix.</summary>
    OutlookMacSource,

    /// <summary>A whole mail folder in one mbox file (Thunderbird); read newest messages first.</summary>
    Mailbox,

    /// <summary>An Outlook data file (.pst, .ost) holding many folders; indexed message by message.</summary>
    DataFile,
}

/// <summary>One mail app's store: the folder, relative to the home folder, that holds its messages.</summary>
/// <param name="App">The mail app, for logs and the spec ("Apple Mail", "Thunderbird", …).</param>
/// <param name="RelativePath">The store below the home folder, '/'-separated.</param>
/// <param name="Format">How its messages are kept.</param>
public sealed record MailStore(string App, string RelativePath, MailStoreFormat Format);

/// <summary>
/// The local mail stores Valafind reads, per platform. They sit in folders that are otherwise skipped (dot folders,
/// AppData, Library), so <see cref="ExclusionRules"/> lets exactly these folders in, and inside them only the files
/// that are messages or mailboxes. All checks here are string checks, so they work for any platform on any host.
/// </summary>
/// <remarks>
/// Not covered: the new Outlook (Windows and Mac) keeps no readable copy of the mail on the computer. Classic Outlook's
/// .pst/.ost files are read wherever they are (an archive in Documents too), not only in its store.
/// </remarks>
public static class MailStores
{
    private static readonly MailStore[] Linux =
    [
        new("Thunderbird", ".thunderbird", MailStoreFormat.Thunderbird),
        new("Thunderbird", "snap/thunderbird/common/.thunderbird", MailStoreFormat.Thunderbird),
        new("Thunderbird", ".var/app/org.mozilla.Thunderbird/.thunderbird", MailStoreFormat.Thunderbird),
        new("Evolution", ".local/share/evolution/mail", MailStoreFormat.Maildir),
        new("Evolution", ".cache/evolution/mail", MailStoreFormat.Maildir),
        new("KMail", ".local/share/local-mail", MailStoreFormat.Maildir),
    ];

    private static readonly MailStore[] Mac =
    [
        new("Apple Mail", "Library/Mail", MailStoreFormat.AppleMail),
        new("Outlook", "Library/Group Containers/UBF8T346G9.Office/Outlook/Outlook 15 Profiles", MailStoreFormat.OutlookMac),
        new("Thunderbird", "Library/Thunderbird/Profiles", MailStoreFormat.Thunderbird),
    ];

    private static readonly MailStore[] Windows =
    [
        new("Thunderbird", "AppData/Roaming/Thunderbird/Profiles", MailStoreFormat.Thunderbird),
        new("Outlook", "AppData/Local/Microsoft/Outlook", MailStoreFormat.OutlookWindows),
    ];

    /// <summary>Thunderbird folders that hold mailboxes; everything else in a profile (settings, address books,
    /// caches) is skipped.</summary>
    private static readonly string[] ThunderbirdMailFolders = ["Mail", "ImapMail"];

    /// <summary>The stores of a platform.</summary>
    internal static IReadOnlyList<MailStore> For(PathFlavor flavor) => flavor switch
    {
        PathFlavor.Windows => Windows,
        PathFlavor.MacOS => Mac,
        _ => Linux,
    };

    /// <summary>The stores of the platform Valafind runs on.</summary>
    public static IReadOnlyList<MailStore> Current => For(UserFileDiscovery.CurrentFlavor);

    /// <summary>
    /// What a file holds when it sits in a mail store of any platform, judged by its path alone (the store's folder
    /// anywhere in the path, then the store's own layout), or null when it is not a message or mailbox of a store.
    /// </summary>
    public static MailFileKind? KindOf(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;
        var normalized = path.Replace('\\', '/');
        foreach (var flavor in (ReadOnlySpan<PathFlavor>)[PathFlavor.Linux, PathFlavor.MacOS, PathFlavor.Windows])
        {
            var comparison = flavor == PathFlavor.Linux ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
            foreach (var store in For(flavor))
            {
                var marker = "/" + store.RelativePath + "/";
                var at = normalized.IndexOf(marker, comparison);
                if (at < 0)
                    continue;
                var inside = normalized[(at + marker.Length)..];
                if (KindInside(store.Format, inside.Split('/', StringSplitOptions.RemoveEmptyEntries)) is { } kind)
                    return kind;
            }
        }
        return null;
    }

    /// <summary>
    /// What a file holds, given its store's format and its path below the store split into parts (the file name
    /// last), or null when the store's app does not keep messages there.
    /// </summary>
    internal static MailFileKind? KindInside(MailStoreFormat format, IReadOnlyList<string> parts)
    {
        if (parts.Count == 0)
            return null;
        var name = parts[^1];
        if (name.Length == 0 || name[0] == '.')
            return null;
        switch (format)
        {
            case MailStoreFormat.AppleMail:
                return name.EndsWith(".emlx", StringComparison.OrdinalIgnoreCase) ? MailFileKind.Emlx : null;
            case MailStoreFormat.OutlookMac:
                return name.EndsWith(".olk15MsgSource", StringComparison.OrdinalIgnoreCase) && HasFolder(parts, "Message Sources", StringComparison.OrdinalIgnoreCase)
                    ? MailFileKind.OutlookMacSource
                    : null;
            case MailStoreFormat.Maildir:
                return InMaildirFolder(parts) ? MailFileKind.Message : null;
            case MailStoreFormat.OutlookWindows:
                return parts.Count == 1 && (name.EndsWith(".ost", StringComparison.OrdinalIgnoreCase) || name.EndsWith(".pst", StringComparison.OrdinalIgnoreCase))
                    ? MailFileKind.DataFile
                    : null;
            case MailStoreFormat.Thunderbird:
                if (!HasAnyFolder(parts, ThunderbirdMailFolders))
                    return null;
                if (InMaildirFolder(parts))
                    return MailFileKind.Message;
                return IsThunderbirdMailboxName(name) ? MailFileKind.Mailbox : null;
            default:
                return null;
        }
    }

    /// <summary>The summary file Thunderbird keeps next to a mailbox; a mailbox file is only read when it has one, so
    /// the other files in a profile's mail folders (filter rules, logs, POP state) are never taken for mail.</summary>
    internal static string ThunderbirdSummaryOf(string mailboxPath) => mailboxPath + ".msf";

    /// <summary>A Thunderbird mailbox is named after its folder ("Inbox", "Sent", "Archives"); files with the
    /// extensions Thunderbird uses for everything else are not mailboxes.</summary>
    private static bool IsThunderbirdMailboxName(string name)
    {
        foreach (var extension in (ReadOnlySpan<string>)[".msf", ".dat", ".html", ".json", ".sqlite", ".js", ".log", ".txt", ".bak", ".tmp", ".mozlz4", ".lock"])
        {
            if (name.EndsWith(extension, StringComparison.OrdinalIgnoreCase))
                return false;
        }
        return true;
    }

    /// <summary>A Maildir message lives in a "cur" or "new" folder, or (Evolution's cache) one folder below it;
    /// "tmp" holds messages still being written.</summary>
    private static bool InMaildirFolder(IReadOnlyList<string> parts)
    {
        for (var i = parts.Count - 2; i >= 0 && i >= parts.Count - 3; i--)
        {
            if (parts[i] is "cur" or "new")
                return true;
        }
        return false;
    }

    private static bool HasFolder(IReadOnlyList<string> parts, string folder, StringComparison comparison)
    {
        for (var i = 0; i < parts.Count - 1; i++)
        {
            if (parts[i].Equals(folder, comparison))
                return true;
        }
        return false;
    }

    private static bool HasAnyFolder(IReadOnlyList<string> parts, string[] folders)
    {
        foreach (var folder in folders)
        {
            if (HasFolder(parts, folder, StringComparison.Ordinal))
                return true;
        }
        return false;
    }
}
