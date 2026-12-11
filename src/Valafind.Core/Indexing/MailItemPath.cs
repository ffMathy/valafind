using Valafind.Core.Extraction;

namespace Valafind.Core.Indexing;

/// <summary>
/// The paths under which the messages inside an Outlook data file are indexed, one entry each:
/// <c>{data file}/{folder}/…/#{key}</c>, for example <c>C:\Users\me\Documents\Outlook Files\me.pst\Inbox\#3f2a9c1e0b7d4a55</c>.
/// The data file acts as a folder of its messages, so removing it (or everything under it) removes them, and listing
/// the paths under it lists them. Such a path never exists on disk.
/// </summary>
public static class MailItemPath
{
    /// <summary>Marks the last part of a message's path.</summary>
    public const char KeyMarker = '#';

    /// <summary>The path of one message: its data file, then its folders, then its key.</summary>
    public static string Compose(string dataFile, IReadOnlyList<string> folders, string key)
    {
        ArgumentNullException.ThrowIfNull(dataFile);
        ArgumentNullException.ThrowIfNull(folders);
        var separator = Path.DirectorySeparatorChar;
        var parts = new List<string>(folders.Count + 2) { Path.TrimEndingDirectorySeparator(dataFile) };
        foreach (var folder in folders)
            parts.Add(FolderPart(folder));
        parts.Add(KeyMarker + key);
        return string.Join(separator, parts);
    }

    /// <summary>The data file a message's path lies in, or null when <paramref name="path"/> is not a message's path.</summary>
    public static string? DataFileOf(string path)
    {
        if (string.IsNullOrEmpty(path))
            return null;
        var last = LastSeparator(path, path.Length);
        if (last < 0 || last + 1 >= path.Length || path[last + 1] != KeyMarker)
            return null;
        for (var end = last; end > 0; end = LastSeparator(path, end))
        {
            var candidate = path[..end];
            if (OutlookDataFile.IsDataFile(candidate))
                return candidate;
        }
        return null;
    }

    /// <summary>True when <paramref name="path"/> is a message inside a data file.</summary>
    public static bool IsItem(string path) => DataFileOf(path) is not null;

    /// <summary>The folders between the data file and the key of a message's path ("Inbox", "Projects"), or empty.</summary>
    public static IReadOnlyList<string> FoldersOf(string path)
    {
        if (DataFileOf(path) is not { } dataFile)
            return [];
        var inner = path[(dataFile.Length + 1)..];
        var parts = inner.Split(['/', '\\'], StringSplitOptions.RemoveEmptyEntries);
        return parts.Length <= 1 ? [] : parts[..^1];
    }

    /// <summary>The key of a message's path, or null.</summary>
    public static string? KeyOf(string path)
    {
        if (!IsItem(path))
            return null;
        return path[(LastSeparator(path, path.Length) + 2)..];
    }

    private static int LastSeparator(string path, int before) =>
        before <= 0 ? -1 : path.LastIndexOfAny(['/', '\\'], before - 1);

    /// <summary>A folder name as one part of a path that full-path normalisation leaves alone: separators and control
    /// characters become '-', trailing dots and spaces are dropped (Windows drops them), and an empty name, "." or ".."
    /// gets a leading '_'.</summary>
    internal static string FolderPart(string folder)
    {
        var chars = (folder ?? string.Empty).Trim().ToCharArray();
        for (var i = 0; i < chars.Length; i++)
        {
            if (chars[i] is '/' or '\\' || char.IsControl(chars[i]))
                chars[i] = '-';
        }
        var part = new string(chars).TrimEnd('.', ' ');
        return part.Length == 0 || part[0] == KeyMarker ? "_" + part : part;
    }
}
