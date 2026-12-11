using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using MimeKit;
using Valafind.Core.Abstractions;
using Valafind.Core.Indexing;

namespace Valafind.Core.Extraction;

/// <summary>
/// Extracts e-mail text with MimeKit: a short header block (Subject, From, To, Date) followed by the body
/// (text/plain preferred, otherwise HTML converted to text). Handles single messages (.eml) and Unix
/// mailboxes (.mbox, up to <see cref="MaxMboxMessages"/> messages or the character budget). Attachments are
/// not extracted. Outlook .msg files are not handled here (see <see cref="MetadataOnlyExtractor"/>).
/// <para>Also reads the messages that mail apps keep on disk (<see cref="MailStores"/>): Apple Mail's .emlx, Outlook for
/// Mac's message sources, Maildir files of Evolution, KMail and Thunderbird, and Thunderbird's mailboxes, of which only
/// the last <see cref="MailboxTailBytes"/> are read, newest message first.</para>
/// </summary>
public sealed partial class MailExtractor : ITextExtractor
{
    /// <summary>Upper bound on messages read from one mailbox file.</summary>
    internal const int MaxMboxMessages = 500;

    /// <summary>How much of the end of a mail app's mailbox is read: its newest messages. Such a mailbox holds a whole
    /// folder and grows for years, so it is never read whole, whatever its size.</summary>
    internal const int MailboxTailBytes = 8 * 1024 * 1024;

    /// <summary>How far into an Outlook for Mac message source its headers are looked for.</summary>
    internal const int OutlookSourceHeadBytes = 64 * 1024;

    /// <summary>Thunderbird's flag for a message deleted but not yet compacted away (X-Mozilla-Status).</summary>
    private const int MozillaExpunged = 0x0008;

    /// <inheritdoc />
    public bool CanHandle(string path) =>
        ExtractionIO.HasExtension(path, ".eml", ".mbox", ".emlx", ".olk15MsgSource") ||
        MailStores.KindOf(path) is { } kind && kind != MailFileKind.DataFile;

    /// <summary>True when the file is read only in part, so its size does not matter (a mail app's mailbox).</summary>
    internal static bool ReadsTailOnly(string path) =>
        !ExtractionIO.HasExtension(path, ".mbox") && MailStores.KindOf(path) == MailFileKind.Mailbox;

    /// <inheritdoc />
    public Task<ExtractedText?> ExtractAsync(string path, ExtractionLimits limits, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(limits);
        cancellationToken.ThrowIfCancellationRequested();
        var sink = new TextAccumulator(limits.MaxChars);
        try
        {
            using var stream = ExtractionIO.OpenRead(path);
            var storeKind = ExtractionIO.HasExtension(path, ".eml", ".mbox") ? null : MailStores.KindOf(path);
            if (storeKind is null && ExtractionIO.HasExtension(path, ".emlx"))
                storeKind = MailFileKind.Emlx;
            if (storeKind is null && ExtractionIO.HasExtension(path, ".olk15MsgSource"))
                storeKind = MailFileKind.OutlookMacSource;
            if (storeKind == MailFileKind.Mailbox)
            {
                if (!AppendNewestFirst(stream, sink, cancellationToken))
                {
                    return Task.FromResult<ExtractedText?>(new ExtractedText(string.Empty, FileKind.Mail));
                }
            }
            else if (storeKind == MailFileKind.Emlx)
            {
                using var message = LoadEmlx(stream, cancellationToken);
                AppendMessage(message, sink);
            }
            else if (storeKind == MailFileKind.OutlookMacSource)
            {
                if (FindHeaderStart(stream) is not { } start)
                {
                    return Task.FromResult<ExtractedText?>(null);
                }

                stream.Position = start;
                using var message = MimeMessage.Load(stream, cancellationToken);
                AppendMessage(message, sink);
            }
            else if (ExtractionIO.HasExtension(path, ".mbox"))
            {
                // Source storage keeps part content in the (seekable) file instead of copying it to memory —
                // the MimeKit 5 equivalent of the old "persistent" parser mode.
                var parser = new MimeParser(stream, MimeFormat.Mbox, MimeContentStorage.Source);
                var count = 0;
                while (!parser.IsEndOfStream && count < MaxMboxMessages && !sink.IsFull)
                {
                    cancellationToken.ThrowIfCancellationRequested();
                    using var message = parser.ParseMessage(cancellationToken);
                    sink.EnsureBlankLine();
                    AppendMessage(message, sink);
                    count++;
                }

                if (count == 0)
                {
                    return Task.FromResult<ExtractedText?>(null);
                }
            }
            else
            {
                using var message = MimeMessage.Load(stream, cancellationToken);
                AppendMessage(message, sink);
            }
        }
        catch (FormatException)
        {
            // MimeKit reports unparseable input with FormatException (e.g. no mbox "From " marker).
            if (sink.Length == 0)
            {
                return Task.FromResult<ExtractedText?>(null);
            }
        }

        return Task.FromResult<ExtractedText?>(new ExtractedText(sink.ToString(), FileKind.Mail));
    }

    /// <summary>
    /// Reads the last <see cref="MailboxTailBytes"/> of a mailbox from the first message that starts there, keeps up to
    /// <see cref="MaxMboxMessages"/> of the newest messages that are not deleted, and appends them newest first.
    /// False when no message starts in that part (one message larger than it).
    /// </summary>
    internal static bool AppendNewestFirst(Stream stream, TextAccumulator sink, CancellationToken cancellationToken)
    {
        var start = Math.Max(0, stream.Length - MailboxTailBytes);
        stream.Position = start;
        var window = new byte[stream.Length - start];
        stream.ReadExactly(window);
        var first = FirstMessageStart(window, atFileStart: start == 0);
        if (first < 0)
        {
            return false;
        }

        var messages = new Queue<string>();
        using var memory = new MemoryStream(window, first, window.Length - first, writable: false);
        var parser = new MimeParser(memory, MimeFormat.Mbox, MimeContentStorage.Source);
        while (!parser.IsEndOfStream)
        {
            cancellationToken.ThrowIfCancellationRequested();
            MimeMessage message;
            try
            {
                message = parser.ParseMessage(cancellationToken);
            }
            catch (FormatException)
            {
                break;
            }

            using (message)
            {
                if (IsExpunged(message))
                {
                    continue;
                }

                var text = new TextAccumulator(sink.Remaining);
                AppendMessage(message, text);
                messages.Enqueue(text.ToString());
                if (messages.Count > MaxMboxMessages)
                {
                    messages.Dequeue();
                }
            }
        }

        if (messages.Count == 0)
        {
            return false;
        }

        foreach (var text in messages.Reverse())
        {
            if (sink.IsFull)
            {
                break;
            }

            sink.EnsureBlankLine();
            sink.Append(text);
        }

        return true;
    }

    /// <summary>Where the first message starts: a "From " line at the very start of the file, or after a line break.</summary>
    internal static int FirstMessageStart(ReadOnlySpan<byte> window, bool atFileStart)
    {
        ReadOnlySpan<byte> marker = "From "u8;
        if (atFileStart && window.StartsWith(marker))
        {
            return 0;
        }

        ReadOnlySpan<byte> separated = "\nFrom "u8;
        var at = window.IndexOf(separated);
        return at < 0 ? -1 : at + 1;
    }

    private static bool IsExpunged(MimeMessage message) =>
        message.Headers["X-Mozilla-Status"] is { } status
        && int.TryParse(status.Trim(), NumberStyles.HexNumber, CultureInfo.InvariantCulture, out var flags)
        && (flags & MozillaExpunged) != 0;

    /// <summary>An Apple Mail message: a line with the message's length in bytes, the message, then a property list.</summary>
    internal static MimeMessage LoadEmlx(Stream stream, CancellationToken cancellationToken)
    {
        long length = 0;
        var digits = 0;
        int next;
        while ((next = stream.ReadByte()) is >= '0' and <= '9' && digits < 18)
        {
            length = (length * 10) + (next - '0');
            digits++;
        }

        while (next is ' ' or '\t' or '\r')
        {
            next = stream.ReadByte();
        }

        if (digits == 0 || next != '\n')
        {
            throw new FormatException("Not an .emlx file: no length line.");
        }

        // The file is at most ExtractionLimits.MaxFileBytes (DocumentReader), so the message fits in memory.
        var message = new byte[Math.Min(stream.Length - stream.Position, length)];
        stream.ReadExactly(message);
        using var bounded = new MemoryStream(message, writable: false);
        return MimeMessage.Load(bounded, cancellationToken);
    }

    /// <summary>
    /// Where the message in an Outlook for Mac message source starts: the first header line ("Received:",
    /// "Return-Path:", "From:", …) at the start of the file or after a line break or a byte that is not text, within
    /// its first <see cref="OutlookSourceHeadBytes"/>; null when there is none.
    /// </summary>
    internal static long? FindHeaderStart(Stream stream)
    {
        var head = new byte[(int)Math.Min(stream.Length, OutlookSourceHeadBytes)];
        stream.Position = 0;
        stream.ReadExactly(head);
        var text = Encoding.Latin1.GetString(head);
        var match = HeaderLine().Match(text);
        return match.Success ? match.Groups["header"].Index : null;
    }

    [GeneratedRegex(@"(?:^|[\x00-\x1f])(?<header>(?:Received|Return-Path|Delivered-To|From|Date|Subject|Message-ID|MIME-Version|To|Reply-To|Sender|X-[A-Za-z0-9-]+):[ \t])", RegexOptions.CultureInvariant | RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture)]
    private static partial Regex HeaderLine();

    internal static void AppendMessage(MimeMessage message, TextAccumulator sink)
    {
        AppendHeader(sink, "Subject", message.Subject);
        AppendHeader(sink, "From", FormatAddresses(message.From));
        AppendHeader(sink, "To", FormatAddresses(message.To));
        if (message.Headers.Contains(HeaderId.Date))
        {
            AppendHeader(sink, "Date", message.Date.ToString("yyyy-MM-dd HH:mm zzz", CultureInfo.InvariantCulture));
        }

        sink.Append('\n');

        var body = message.TextBody;
        if (!string.IsNullOrWhiteSpace(body))
        {
            sink.Append(body.Trim());
        }
        else if (message.HtmlBody is { Length: > 0 } html)
        {
            HtmlText.AppendText(html, sink);
        }
    }

    private static void AppendHeader(TextAccumulator sink, string name, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return;
        }

        sink.Append(name);
        sink.Append(": ");
        sink.Append(value.Trim());
        sink.Append('\n');
    }

    private static string FormatAddresses(InternetAddressList list)
    {
        var parts = new List<string>(list.Count);
        foreach (var address in list)
        {
            parts.Add(address switch
            {
                MailboxAddress { Name.Length: > 0 } m => $"{m.Name} <{m.Address}>",
                MailboxAddress m => m.Address,
                GroupAddress g => g.Name ?? string.Empty,
                _ => address.ToString(),
            });
        }

        return string.Join(", ", parts);
    }
}
