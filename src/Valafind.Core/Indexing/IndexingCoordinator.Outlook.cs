using Microsoft.Extensions.Logging;
using Valafind.Core.Abstractions;
using Valafind.Core.Extraction;

namespace Valafind.Core.Indexing;

public sealed partial class IndexingCoordinator
{
    /// <summary>Entries listed per page when collecting what the index holds for one data file.</summary>
    private const int DataFilePage = 1000;

    /// <summary>Data files found in use and logged as such; Outlook writes its file all the time while it runs, and each
    /// write is a change, so the log says it once until the file can be read again.</summary>
    private readonly HashSet<string> _lockedDataFiles = new(StringComparer.Ordinal);

    /// <summary>
    /// Indexes every e-mail in an Outlook data file as its own entry (<see cref="MailItemPath"/>), newest first. A message
    /// already in the index with the same size and modification time is left alone, so after the first pass only new
    /// and changed messages are read and embedded; messages that left the file (deleted, moved to another folder) are
    /// removed. Each message is stored as soon as it is embedded, so an interrupted pass loses nothing.
    /// </summary>
    /// <returns>False when the file could not be opened (Outlook holds it) or the pass stopped early: the file's own entry
    /// is then not updated, so it is tried again. True when every message is in the index, and also when the file is
    /// not one XstReader can read (it is then indexed by name only).</returns>
    private bool IndexMessages(string dataFile, IndexPhase phase, CancellationToken cancellationToken)
    {
        OutlookDataFile file;
        try
        {
            file = OutlookDataFile.Open(dataFile);
        }
        catch (IOException e)
        {
            NoteLocked(dataFile, e);
            return false;
        }
        catch (Exception e) when (e is InvalidDataException or UnauthorizedAccessException)
        {
            IndexingLog.DataFileUnreadable(_logger, e, dataFile);
            return true;
        }

        using (file)
        {
            IReadOnlyList<OutlookMessage> messages;
            var readStarted = _time.GetTimestamp();
            try
            {
                messages = file.ListMessages(cancellationToken);
            }
            catch (IOException e)
            {
                NoteLocked(dataFile, e);
                return false;
            }
            lock (_lockedDataFiles)
                _lockedDataFiles.Remove(dataFile);
            Rest(_time.GetElapsedTime(readStarted), cancellationToken);

            var known = IndexedMessages(dataFile);
            var present = new HashSet<string>(_pathComparer);
            var maxChars = (_reader as DocumentReader)?.Limits.MaxChars ?? new ExtractionLimits().MaxChars;
            var complete = true;
            foreach (var message in messages)
            {
                cancellationToken.ThrowIfCancellationRequested();
                var path = MailItemPath.Compose(dataFile, message.Folders, message.Key);
                present.Add(path);
                if (known.TryGetValue(path, out var stored) &&
                    stored.Size == message.Size && stored.ModifiedUtc.UtcTicks == message.Modified.UtcTicks)
                    continue;

                WaitForTurn(cancellationToken);
                SetCurrentFile(path);
                string text;
                readStarted = _time.GetTimestamp();
                try
                {
                    text = file.ReadText(message, maxChars);
                }
                catch (IOException e)
                {
                    NoteLocked(dataFile, e);
                    return false;
                }
#pragma warning disable CA1031 // a damaged message must not stop the others
                catch (Exception e) when (e is not OperationCanceledException)
#pragma warning restore CA1031
                {
                    IndexingLog.ReadFailed(_logger, e, path);
                    text = string.Empty;
                }
                Rest(_time.GetElapsedTime(readStarted), cancellationToken);

                var title = string.IsNullOrWhiteSpace(message.Subject) ? "(no subject)" : message.Subject.Trim();
                var entry = new FileEntry(path, message.Size, message.Modified, FileKind.Mail, phase, Title: title);
                var where = string.Join(" / ", [Path.GetFileName(dataFile), .. message.Folders]);
                if (!EmbedAndStore(entry, text, title, title + " — " + where, media: false, cancellationToken))
                    complete = false;
            }

            // Messages no longer in the file. Only after a full listing, so a pass that stopped early never removes any.
            foreach (var path in known.Keys)
            {
                if (!present.Contains(path))
                    TryStore(() => _store.RemoveFile(path), "remove");
            }
            return complete;
        }
    }

    private void NoteLocked(string dataFile, IOException e)
    {
        bool first;
        lock (_lockedDataFiles)
            first = _lockedDataFiles.Add(dataFile);
        if (first)
            IndexingLog.DataFileLocked(_logger, e, dataFile);
    }

    /// <summary>The messages of <paramref name="dataFile"/> the index holds, with the size and time they were indexed at.</summary>
    private Dictionary<string, FileFingerprint> IndexedMessages(string dataFile)
    {
        var result = new Dictionary<string, FileFingerprint>(_pathComparer);
        if (_store is not IIndexedPathSource source)
            return result;
        try
        {
            string? after = null;
            while (true)
            {
                var page = source.GetIndexedPaths(dataFile, after, DataFilePage);
                var items = page.Select(p => p.Path).Where(MailItemPath.IsItem).ToList();
                if (_store is IIndexedEntrySource entries)
                {
                    var found = entries.GetEntries(items);
                    for (var i = 0; i < items.Count; i++)
                    {
                        if (found[i] is { } entry)
                            result[items[i]] = new FileFingerprint(entry.Size, entry.ModifiedUtc);
                    }
                }
                else
                {
                    foreach (var item in items)
                    {
                        if (_store.GetFingerprint(item) is { } fingerprint)
                            result[item] = fingerprint;
                    }
                }
                if (page.Count < DataFilePage)
                    break;
                after = page[^1].Key;
            }
        }
        catch (Exception e) when (e is not OperationCanceledException)
        {
            IndexingLog.ListPathsFailed(_logger, e);
        }
        return result;
    }
}

internal static partial class IndexingLog
{
    [LoggerMessage(41, LogLevel.Information, "Outlook data file {Path} is in use (Outlook has it open); its mail is indexed once it is free")]
    public static partial void DataFileLocked(ILogger logger, Exception exception, string path);

    [LoggerMessage(42, LogLevel.Information, "Outlook data file {Path} could not be read; indexing it by name only")]
    public static partial void DataFileUnreadable(ILogger logger, Exception exception, string path);
}
