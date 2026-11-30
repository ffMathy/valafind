using System.Runtime.Versioning;
using Microsoft.Win32;

namespace Valafind.Core.Platform;

/// <summary>
/// The folders cloud sync clients keep in step with the cloud (OneDrive, iCloud Drive, Dropbox, …), looked up once.
/// A file is in a cloud folder when one of them holds it, at any depth, whether or not its content is on this device.
/// </summary>
internal sealed class CloudFolders
{
    private static readonly Lazy<CloudFolders> Current = new(() => Find(
        Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
        Environment.GetEnvironmentVariable,
        OperatingSystem.IsWindows() ? WindowsSyncRoots : static () => []));

    private readonly string[] _roots;
    private readonly StringComparison _comparison;

    internal CloudFolders(IEnumerable<string> roots, StringComparison comparison)
    {
        _comparison = comparison;
        _roots = roots
            .Where(r => !string.IsNullOrWhiteSpace(r))
            .Select(r => Path.TrimEndingDirectorySeparator(r.Trim()) + Path.DirectorySeparatorChar)
            .Where(r => r.Length > 1)
            .Distinct(comparison == StringComparison.Ordinal ? StringComparer.Ordinal : StringComparer.OrdinalIgnoreCase)
            .ToArray();
    }

    /// <summary>The cloud folders of the current user.</summary>
    public static CloudFolders Default => Current.Value;

    /// <summary>The folders, each ending in a directory separator.</summary>
    public IReadOnlyList<string> Roots => _roots;

    /// <summary>True when a cloud folder holds <paramref name="path"/>.</summary>
    public bool Contains(string path)
    {
        foreach (var root in _roots)
        {
            if (path.StartsWith(root, _comparison))
                return true;
        }
        return false;
    }

    /// <summary>The cloud folders under <paramref name="home"/>, from the environment and (on Windows) the sync roots
    /// the system has registered. Only folders that exist are kept.</summary>
    internal static CloudFolders Find(string home, Func<string, string?> environment, Func<IEnumerable<string>> syncRoots,
        Func<string, bool>? exists = null, Func<string, string, IEnumerable<string>>? subfolders = null)
    {
        exists ??= Directory.Exists;
        subfolders ??= SafeSubfolders;
        var found = new List<string>();
        var comparison = OperatingSystem.IsLinux() ? StringComparison.Ordinal : StringComparison.OrdinalIgnoreCase;
        if (string.IsNullOrEmpty(home))
            return new CloudFolders(found, comparison);

        if (OperatingSystem.IsWindows())
        {
            foreach (var variable in new[] { "OneDrive", "OneDriveConsumer", "OneDriveCommercial" })
            {
                if (environment(variable) is { Length: > 0 } oneDrive)
                    found.Add(oneDrive);
            }
            found.AddRange(subfolders(home, "OneDrive*"));
            found.Add(Path.Combine(home, "iCloudDrive"));
            found.AddRange(syncRoots());
        }
        else if (OperatingSystem.IsMacOS())
        {
            found.Add(Path.Combine(home, "Library", "Mobile Documents"));
            found.AddRange(subfolders(Path.Combine(home, "Library", "CloudStorage"), "*"));
        }
        found.Add(Path.Combine(home, "Dropbox"));
        return new CloudFolders(found.Where(f => SafeExists(exists, f)), comparison);
    }

    private static bool SafeExists(Func<string, bool> exists, string path)
    {
        try
        {
            return exists(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return false;
        }
    }

    private static string[] SafeSubfolders(string directory, string pattern)
    {
        try
        {
            if (!Directory.Exists(directory))
                return [];
            return Directory.GetDirectories(directory, pattern, new EnumerationOptions { IgnoreInaccessible = true, RecurseSubdirectories = false });
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return [];
        }
    }

    /// <summary>The folders Cloud Files sync clients (OneDrive, Dropbox, Google Drive, …) registered with Windows.</summary>
    [SupportedOSPlatform("windows")]
    private static List<string> WindowsSyncRoots()
    {
        var roots = new List<string>();
        try
        {
            using var manager = Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\SyncRootManager");
            if (manager is null)
                return roots;
            foreach (var name in manager.GetSubKeyNames())
            {
                using var users = manager.OpenSubKey(name + @"\UserSyncRoots");
                if (users is null)
                    continue;
                foreach (var value in users.GetValueNames())
                {
                    if (users.GetValue(value) is string path && path.Length > 0)
                        roots.Add(path);
                }
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or System.Security.SecurityException)
        {
        }
        return roots;
    }
}
