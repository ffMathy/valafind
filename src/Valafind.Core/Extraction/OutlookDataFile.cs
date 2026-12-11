using System.Globalization;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using MimeKit;
using Valafind.Core.Indexing;
using XstReader;
using XstReader.ElementProperties;

namespace Valafind.Core.Extraction;

/// <summary>
/// Reads the mail in an Outlook data file (.pst, .ost) with XstReader: every e-mail of every folder, each with a key
/// that stays the same while the message stays in its folder, so the indexer can tell new messages from ones it already
/// has. Contacts, appointments, tasks and notes are left out. No Outlook component is needed.
/// </summary>
/// <remarks>
/// <para>Outlook keeps the data files it has open locked; opening one then fails with an <see cref="IOException"/>, and
/// the caller tries again once the file changes (Outlook closing it). Every read of a damaged message is caught: the
/// message is skipped, the rest are still listed.</para>
/// <para>XstReader's own clean-up (<c>XstFile.Dispose</c>, <c>ClearContents</c>) runs on a thread of its own that reads
/// the file again, so a failure there (the file gone or locked by then) would end the process. It is never called: this
/// class opens the file itself, hands the stream to XstReader, closes it itself, and frees each message's properties as
/// soon as they are read.</para>
/// </remarks>
public sealed class OutlookDataFile : IDisposable
{
    /// <summary>Folders below which Outlook keeps the user's own folders; the folders above them are system folders and
    /// are not shown in a message's folder path.</summary>
    private static readonly HashSet<string> TopFolders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Top of Personal Folders", "Top of Outlook data file", "Top of Information Store", "IPM_SUBTREE",
    };

    /// <summary>XstReader's lazily opened stream; set to ours so that it is opened with the sharing Outlook needs and
    /// closed when we say so.</summary>
    private static readonly FieldInfo? ReadStreamField =
        typeof(XstFile).GetField("_ReadStream", BindingFlags.Instance | BindingFlags.NonPublic);

    /// <summary>Folder levels and folders read at most: a damaged file can describe a folder tree that never ends.</summary>
    internal const int MaxFolderDepth = 32, MaxFolders = 20_000;

    private readonly XstFile _file;
    private readonly FileStream _stream;
    private readonly Dictionary<string, XstMessage> _messages = new(StringComparer.Ordinal);
    private int _folders;

    private OutlookDataFile(XstFile file, FileStream stream)
    {
        _file = file;
        _stream = stream;
    }

    /// <summary>True for the extensions of Outlook data files.</summary>
    public static bool IsDataFile(string path) => ExtractionIO.HasExtension(path, ".pst", ".ost");

    /// <summary>Opens a data file. Throws <see cref="IOException"/> when it cannot be read (locked by Outlook, gone) and
    /// <see cref="InvalidDataException"/> when it is not a data file XstReader understands.</summary>
    public static OutlookDataFile Open(string path)
    {
        if (ReadStreamField?.FieldType != typeof(FileStream))
            throw new InvalidDataException("This XstReader version cannot be given a stream.");
        var stream = new FileStream(path, new FileStreamOptions
        {
            Mode = FileMode.Open,
            Access = FileAccess.Read,
            Share = FileShare.ReadWrite | FileShare.Delete,
            Options = FileOptions.RandomAccess,
        });
        try
        {
            var file = new XstFile(path);
            ReadStreamField.SetValue(file, stream);
            try
            {
                _ = file.RootFolder.DisplayName;
            }
            catch (Exception e) when (e is not IOException and not OperationCanceledException)
            {
                throw new InvalidDataException("Not a readable Outlook data file.", e);
            }
            return new OutlookDataFile(file, stream);
        }
        catch
        {
            stream.Dispose();
            throw;
        }
    }

    /// <summary>
    /// Every e-mail in the file, newest first; with <paramref name="onlyFolder"/> (the folders of a message's path, see
    /// <see cref="MailItemPath.FoldersOf"/>) only the e-mail of that folder, without reading the others. Listing reads
    /// only each message's properties, not its body; call <see cref="ReadText"/> for the messages that need it.
    /// </summary>
    public IReadOnlyList<OutlookMessage> ListMessages(CancellationToken cancellationToken, IReadOnlyList<string>? onlyFolder = null)
    {
        var messages = new List<OutlookMessage>();
        _messages.Clear();
        _folders = 0;
        Walk(_file.RootFolder, [], onlyFolder, messages, cancellationToken);
        messages.Sort((a, b) => b.Date.CompareTo(a.Date));
        return messages;
    }

    private void Walk(XstFolder folder, List<string> trail, IReadOnlyList<string>? onlyFolder, List<OutlookMessage> messages,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        if (trail.Count > MaxFolderDepth || ++_folders > MaxFolders)
            return;
        var folderPath = VisibleFolders(trail);
        if (onlyFolder is null || Matches(folderPath, onlyFolder, whole: true))
        {
            foreach (var message in Guarded(() => folder.GetMessages().ToList()) ?? [])
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (Describe(message, folderPath) is { } described)
                    messages.Add(described);
            }
        }

        foreach (var child in Guarded(() => folder.GetFolders().ToList()) ?? [])
        {
            if (Guarded(() => child.DisplayName) is not { } name)
                continue;
            trail.Add(name);
            // Below the top folder the visible path only grows, so a folder off the way to the wanted one is skipped.
            var skip = onlyFolder is not null && trail.Any(TopFolders.Contains) && !Matches(VisibleFolders(trail), onlyFolder, whole: false);
            if (!skip)
                Walk(child, trail, onlyFolder, messages, cancellationToken);
            trail.RemoveAt(trail.Count - 1);
        }
    }

    /// <summary>
    /// Writes the message a path from <see cref="MailItemPath"/> names as an .eml file in <paramref name="directory"/>
    /// (named after its subject), so a mail app can open it, and returns its path; null when the data file no longer
    /// holds the message. Earlier exports there that are more than a day old are deleted. Throws like <see cref="Open"/>.
    /// </summary>
    public static string? ExportToEml(string itemPath, string directory, CancellationToken cancellationToken)
    {
        using var mime = ReadItem(itemPath, (file, message) => file.ToMimeMessage(message), cancellationToken);
        if (mime is null)
            return null;
        Directory.CreateDirectory(directory);
        foreach (var old in Directory.EnumerateFiles(directory, "*.eml"))
        {
            try
            {
                if (File.GetLastWriteTimeUtc(old) < DateTime.UtcNow.AddDays(-1))
                    File.Delete(old);
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException)
            {
                // Still open in the mail app: next time.
            }
        }

        var name = new StringBuilder();
        foreach (var c in string.IsNullOrWhiteSpace(mime.Subject) ? "message" : mime.Subject.Trim())
        {
            if (name.Length >= 80)
                break;
            name.Append(char.IsControl(c) || Path.GetInvalidFileNameChars().Contains(c) || c is '/' or '\\' or ':' or '*' or '?' or '"' or '<' or '>' or '|' ? '_' : c);
        }
        var stem = name.ToString().Trim().TrimEnd('.');
        var target = Path.Combine(directory, (stem.Length == 0 ? "message" : stem) + " (" + MailItemPath.KeyOf(itemPath) + ").eml");
        mime.WriteTo(target, cancellationToken);
        return target;
    }

    /// <summary>True when <paramref name="folders"/>, as spelled in a path, equal <paramref name="wanted"/> (or, unless
    /// <paramref name="whole"/>, lead to it).</summary>
    private static bool Matches(IReadOnlyList<string> folders, IReadOnlyList<string> wanted, bool whole)
    {
        if (folders.Count > wanted.Count || (whole && folders.Count != wanted.Count))
            return false;
        for (var i = 0; i < folders.Count; i++)
        {
            if (!string.Equals(MailItemPath.FolderPart(folders[i]), wanted[i], StringComparison.Ordinal))
                return false;
        }
        return true;
    }

    /// <summary>The message a path from <see cref="MailItemPath"/> names, read from <paramref name="dataFile"/> with
    /// <paramref name="read"/>; null when the file no longer holds it. Throws like <see cref="Open"/>.</summary>
    public static T? ReadItem<T>(string itemPath, Func<OutlookDataFile, OutlookMessage, T> read, CancellationToken cancellationToken)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(read);
        if (MailItemPath.DataFileOf(itemPath) is not { } dataFile || MailItemPath.KeyOf(itemPath) is not { } key)
            return null;
        using var file = Open(dataFile);
        var message = file.ListMessages(cancellationToken, MailItemPath.FoldersOf(itemPath)).FirstOrDefault(m => m.Key == key);
        return message is null ? null : read(file, message);
    }

    /// <summary>The folders of <paramref name="trail"/> a person sees in Outlook: those below its top folder.</summary>
    internal static IReadOnlyList<string> VisibleFolders(IReadOnlyList<string> trail)
    {
        for (var i = trail.Count - 1; i >= 0; i--)
        {
            if (TopFolders.Contains(trail[i]))
                return [.. trail.Skip(i + 1)];
        }
        return [.. trail];
    }

    private OutlookMessage? Describe(XstMessage message, IReadOnlyList<string> folders)
    {
        try
        {
            var messageClass = message.PropertyValue(PropertyCanonicalName.PidTagMessageClass) as string ?? string.Empty;
            if (!IsMail(messageClass))
                return null;
            var subject = message.Subject ?? string.Empty;
            var date = ToUtc(message.Date ?? message.ReceivedTime ?? message.SubmittedTime);
            var modified = ToUtc(message.LastModificationTime) is var m && m > DateTimeOffset.MinValue ? m : date;
            var size = message.PropertyValue(PropertyCanonicalName.PidTagMessageSize) is int s and > 0 ? s : 1;
            var key = UniqueKey(KeyOf(folders, message.InternetMessageId, subject, date));
            _messages[key] = message;
            return new OutlookMessage(key, folders, subject, date, modified, size);
        }
        catch (Exception e) when (e is not OperationCanceledException and not IOException)
        {
            return null;
        }
        finally
        {
            // Read again when the text is needed; a large .ost holds far too many messages to keep them all.
            message.Properties.ClearContents();
        }
    }

    /// <summary>E-mail, signed or encrypted e-mail, meeting requests and replies; not contacts, appointments, tasks,
    /// notes or Outlook's own hidden items.</summary>
    internal static bool IsMail(string messageClass) =>
        messageClass.StartsWith("IPM.Note", StringComparison.OrdinalIgnoreCase) ||
        messageClass.StartsWith("IPM.Schedule.Meeting", StringComparison.OrdinalIgnoreCase);

    /// <summary>A short key from what does not change while a message stays in its folder.</summary>
    internal static string KeyOf(IReadOnlyList<string> folders, string? messageId, string subject, DateTimeOffset date)
    {
        var text = string.Join('\u001f', folders) + "\u001e" + (messageId ?? string.Empty) + "\u001e" + subject + "\u001e" +
                   date.UtcTicks.ToString(CultureInfo.InvariantCulture);
        Span<byte> hash = stackalloc byte[32];
        SHA256.HashData(Encoding.UTF8.GetBytes(text), hash);
        return Convert.ToHexStringLower(hash[..8]);
    }

    /// <summary>Copies of one message in one folder get the same key; the later ones get a number after it.</summary>
    private string UniqueKey(string key)
    {
        if (!_messages.ContainsKey(key))
            return key;
        for (var n = 2; ; n++)
        {
            var numbered = key + "-" + n.ToString(CultureInfo.InvariantCulture);
            if (!_messages.ContainsKey(numbered))
                return numbered;
        }
    }

    private static DateTimeOffset ToUtc(DateTime? time) => time switch
    {
        null => DateTimeOffset.MinValue,
        { Kind: DateTimeKind.Unspecified } t => new DateTimeOffset(DateTime.SpecifyKind(t, DateTimeKind.Utc)),
        { } t => new DateTimeOffset(t.ToUniversalTime()),
    };

    /// <summary>A listed message as text, in the same shape as other e-mail (Subject, From, To, Date, then the body), at
    /// most <paramref name="maxChars"/> long. Attachments are not read. The message is let go of afterwards: read each
    /// message once.</summary>
    public string ReadText(OutlookMessage message, int maxChars)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (!_messages.Remove(message.Key, out var source))
            throw new ArgumentException("Not a message of this listing, or already read.", nameof(message));
        var sink = new TextAccumulator(maxChars);
        Append(sink, "Subject", message.Subject);
        Append(sink, "From", Guarded(() => source.From));
        Append(sink, "To", Guarded(() => source.To));
        Append(sink, "Cc", Guarded(() => source.Cc));
        if (message.Date > DateTimeOffset.MinValue)
            Append(sink, "Date", message.Date.ToString("yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture));
        sink.Append('\n');
        var body = Guarded(() => source.Body);
        if (body?.Text is { Length: > 0 } text)
        {
            switch (body.Format)
            {
                case XstMessageBodyFormat.Html:
                    HtmlText.AppendText(text, sink);
                    break;
                case XstMessageBodyFormat.Rtf:
                    sink.Append(RtfExtractor.ToText(text, Math.Max(0, sink.Remaining)));
                    break;
                default:
                    sink.Append(text.Trim());
                    break;
            }
        }
        return sink.ToString();
    }

    /// <summary>A listed message as a standalone e-mail (headers and body; attachments left out), to open in a mail app.</summary>
    public MimeMessage ToMimeMessage(OutlookMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        if (!_messages.TryGetValue(message.Key, out var source))
            throw new ArgumentException("Not a message of this listing.", nameof(message));
        var mime = new MimeMessage { Subject = message.Subject };
        if (message.Date > DateTimeOffset.MinValue)
            mime.Date = message.Date;
        AddAddress(mime.From, Guarded(() => source.From), Guarded(() => source.Recipients?.Sender?.Address));
        foreach (var recipient in Guarded(() => source.Recipients?.To?.ToList()) ?? [])
            AddAddress(mime.To, recipient.DisplayName, recipient.Address);
        foreach (var recipient in Guarded(() => source.Recipients?.Cc?.ToList()) ?? [])
            AddAddress(mime.Cc, recipient.DisplayName, recipient.Address);
        if (Guarded(() => source.InternetMessageId) is { Length: > 2 } id)
            mime.MessageId = id.Trim().Trim('<', '>');

        var builder = new BodyBuilder();
        var body = Guarded(() => source.Body);
        switch (body?.Format)
        {
            case XstMessageBodyFormat.Html:
                builder.HtmlBody = body.Text;
                break;
            case XstMessageBodyFormat.Rtf:
                builder.TextBody = RtfExtractor.ToText(body.Text ?? string.Empty, int.MaxValue / 2);
                break;
            default:
                builder.TextBody = body?.Text ?? string.Empty;
                break;
        }
        mime.Body = builder.ToMessageBody();
        return mime;
    }

    private static void AddAddress(InternetAddressList list, string? name, string? address)
    {
        if (!string.IsNullOrWhiteSpace(address) && address.Contains('@', StringComparison.Ordinal) &&
            MailboxAddress.TryParse(address, out var mailbox))
        {
            mailbox.Name = string.IsNullOrWhiteSpace(name) ? null : name;
            list.Add(mailbox);
        }
        else if (!string.IsNullOrWhiteSpace(name))
        {
            list.Add(new GroupAddress(name, []));
        }
    }

    private static void Append(TextAccumulator sink, string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return;
        sink.Append(name);
        sink.Append(": ");
        sink.Append(value.Trim());
        sink.Append('\n');
    }

    /// <summary>Runs one XstReader read; a damaged part of the file yields null instead of an exception. A file that
    /// cannot be read at all (locked, gone) still throws.</summary>
    private static T? Guarded<T>(Func<T?> read)
    {
        try
        {
            return read();
        }
        catch (Exception e) when (e is not OperationCanceledException and not IOException)
        {
            return default;
        }
    }

    /// <summary>Closes the file. XstReader's own clean-up is not run (see the remarks).</summary>
    public void Dispose()
    {
        _messages.Clear();
        _stream.Dispose();
    }
}

/// <summary>One e-mail in an <see cref="OutlookDataFile"/> listing.</summary>
/// <param name="Key">Stays the same while the message stays in its folder; unique within the file.</param>
/// <param name="Folders">Its folder and the folders above it, as Outlook shows them ("Inbox", "Projects").</param>
/// <param name="Subject">Its subject (may be empty).</param>
/// <param name="Date">When it was sent or received (UTC), or <see cref="DateTimeOffset.MinValue"/>.</param>
/// <param name="Modified">When Outlook last changed it; with <paramref name="Size"/> it tells a changed message.</param>
/// <param name="Size">Its size in bytes as Outlook records it.</param>
public sealed record OutlookMessage(string Key, IReadOnlyList<string> Folders, string Subject,
    DateTimeOffset Date, DateTimeOffset Modified, long Size);
