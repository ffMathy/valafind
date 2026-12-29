using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using Valafind.Core.Indexing;

namespace Valafind.Core.Platform;

/// <summary>The folders Windows Search indexes, and the folders inside them that it leaves out.</summary>
public sealed record WindowsSearchLocations(IReadOnlyList<string> Folders, IReadOnlyList<string> Excludes);

/// <summary>One rule of Windows Search: a location ("file:///C:\Users\") it indexes, or one it leaves out.</summary>
internal readonly record struct SearchScopeRule(string Url, bool IsIncluded);

/// <summary>
/// Reads the locations picked in Windows' own indexer (Control Panel → Indexing Options) through the Windows Search
/// API. Nothing is ever changed there.
/// </summary>
public static partial class WindowsSearchScope
{
    /// <summary>Starting the search service can take a moment; without an answer by then the home folder is used.</summary>
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(5);

    /// <summary>The indexed locations, or null when this is not Windows, Windows Search is off or missing, it does not
    /// answer in time, or it indexes no folder that exists.</summary>
    public static WindowsSearchLocations? Read(string home)
    {
        if (!OperatingSystem.IsWindows())
            return null;
        try
        {
            // A thread-pool thread: COM needs the multithreaded apartment, and a service that hangs must not hold up the start.
            var read = Task.Run(() => OperatingSystem.IsWindows() ? ReadFromWindows(home) : null);
            return read.Wait(Timeout) ? read.Result : null;
        }
        catch (AggregateException)
        {
            return null;
        }
    }

    /// <summary>Turns the rules into folders. <paramref name="isIncluded"/> is Windows' verdict on a location (null when
    /// it gives none, then the rule itself decides), since a rule can be overruled by a later one.</summary>
    internal static WindowsSearchLocations? Resolve(IReadOnlyList<SearchScopeRule> rules, string home,
        Func<string, bool?> isIncluded, Func<string, bool> exists, Func<string, IEnumerable<string>> subfolders)
    {
        var paths = new ExclusionRules(PathFlavor.Windows, home, [], null, [], null);

        var included = new List<string>();
        foreach (var rule in rules)
        {
            if (rule.IsIncluded && ToPath(rule.Url) is { } path && !path.Contains('*') && isIncluded(rule.Url) != false && exists(path))
                included.Add(paths.Normalize(path));
        }
        // A location inside another one is covered by it.
        var folders = included.Distinct(StringComparer.OrdinalIgnoreCase)
            .Where(f => !included.Any(o => !o.Equals(f, StringComparison.OrdinalIgnoreCase) && paths.IsUnder(f, o)))
            .ToList();
        if (folders.Count == 0)
            return null;

        // The home folder's AppData is skipped by a rule of its own, which lets the mail apps' folders through.
        var appData = paths.Combine(paths.Normalize(home), "AppData");
        var excludes = new List<string>();
        foreach (var rule in rules)
        {
            if (rule.IsIncluded || ToPath(rule.Url) is not { } pattern)
                continue;
            foreach (var path in Expand(paths.Normalize(pattern), subfolders))
            {
                if (folders.Any(f => paths.IsUnder(path, f)) && !paths.IsUnder(path, appData)
                    && isIncluded(pattern.Contains('*') ? $@"file:///{path}\" : rule.Url) != true && exists(path))
                    excludes.Add(path);
            }
        }
        return new WindowsSearchLocations(folders, [.. excludes.Distinct(StringComparer.OrdinalIgnoreCase)]);
    }

    /// <summary>The path of a file location: "file:///C:\Users\", "file:///D:\[volume id]\Photos\" or
    /// "file://server/share/". Null for anything else (mail, history, "file:///*\name").</summary>
    internal static string? ToPath(string url)
    {
        const string Scheme = "file:";
        if (!url.StartsWith(Scheme, StringComparison.OrdinalIgnoreCase))
            return null;
        var path = url[Scheme.Length..].Replace('/', '\\').TrimStart('\\');
        if (path.Length == 0 || path[0] == '*')
            return null;
        if (path.Length < 2 || path[1] != ':')
            return @"\\" + path;
        if (!char.IsAsciiLetter(path[0]))
            return null;
        if (path.Length == 2)
            return path + '\\';
        if (path[2] != '\\')
            return null;
        // Drives other than the system's carry their volume id.
        if (path.Length > 3 && path[3] == '[' && path.IndexOf(']') is var end and > 0 && Guid.TryParse(path.AsSpan(4, end - 4), out _))
            path = path[..3] + path[(end + 1)..].TrimStart('\\');
        return path;
    }

    /// <summary>The folders a pattern such as "C:\Users\*\AppData" stands for. A "*" in the place of one folder is
    /// understood; other wildcards name files or parts of names, which are left to Valafind's own rules.</summary>
    private static IEnumerable<string> Expand(string pattern, Func<string, IEnumerable<string>> subfolders)
    {
        const string AnyFolder = @"\*\";
        var star = pattern.IndexOf('*');
        if (star < 0)
            return [pattern];
        var at = pattern.IndexOf(AnyFolder, StringComparison.Ordinal);
        if (at < 0 || star != at + 1 || pattern.IndexOf('*', star + 1) >= 0)
            return [];
        var parent = at == 2 ? pattern[..3] : pattern[..at];
        return subfolders(parent).Select(folder => folder.TrimEnd('\\') + pattern[(star + 1)..]);
    }

    private static string[] Subfolders(string path)
    {
        try
        {
            return Directory.GetDirectories(path);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException)
        {
            return [];
        }
    }

    // ------------------------------------------------------------------ Windows Search (searchapi.h)

    private static readonly Guid ClsidSearchManager = new("7D096C5F-AC08-4F1F-BEB7-5C22C517CE39");
    private static readonly Guid IidSearchManager = new("AB310581-AC80-11D1-8DF3-00C04FB6EF69");
    private const uint ClsctxLocalServer = 4;

    // Positions in the interfaces' method tables, counted from IUnknown's QueryInterface, AddRef and Release.
    private const int ManagerGetCatalog = 10;
    private const int CatalogGetCrawlScopeManager = 28;
    private const int ScopeEnumerateScopeRules = 10;
    private const int ScopeIncludedInCrawlScope = 13;
    private const int EnumNext = 3;
    private const int RuleGetPatternOrUrl = 3;
    private const int RuleGetIsIncluded = 4;

    [SupportedOSPlatform("windows")]
    private static unsafe WindowsSearchLocations? ReadFromWindows(string home)
    {
        nint manager = 0, catalog = 0, scope = 0, rules = 0;
        try
        {
            if (CoCreateInstance(ClsidSearchManager, 0, ClsctxLocalServer, IidSearchManager, out manager) < 0)
                return null;
            fixed (char* name = "SystemIndex")
            {
                if (((delegate* unmanaged[Stdcall]<nint, char*, nint*, int>)Slot(manager, ManagerGetCatalog))(manager, name, &catalog) < 0)
                    return null;
            }
            if (((delegate* unmanaged[Stdcall]<nint, nint*, int>)Slot(catalog, CatalogGetCrawlScopeManager))(catalog, &scope) < 0
                || ((delegate* unmanaged[Stdcall]<nint, nint*, int>)Slot(scope, ScopeEnumerateScopeRules))(scope, &rules) < 0)
                return null;

            var found = new List<SearchScopeRule>();
            while (true)
            {
                nint rule = 0;
                uint fetched = 0;
                // S_OK for each rule, S_FALSE after the last one.
                if (((delegate* unmanaged[Stdcall]<nint, uint, nint*, uint*, int>)Slot(rules, EnumNext))(rules, 1, &rule, &fetched) != 0 || rule == 0)
                    break;
                try
                {
                    char* url = null;
                    var included = 0;
                    if (((delegate* unmanaged[Stdcall]<nint, char**, int>)Slot(rule, RuleGetPatternOrUrl))(rule, &url) < 0 || url is null)
                        continue;
                    var text = new string(url);
                    Marshal.FreeCoTaskMem((nint)url);
                    if (((delegate* unmanaged[Stdcall]<nint, int*, int>)Slot(rule, RuleGetIsIncluded))(rule, &included) >= 0)
                        found.Add(new SearchScopeRule(text, included != 0));
                }
                finally
                {
                    Marshal.Release(rule);
                }
            }

            var scopeManager = scope;
            return Resolve(found, home, url => IsIncluded(scopeManager, url), Directory.Exists, Subfolders);
        }
        finally
        {
            foreach (var pointer in new[] { rules, scope, catalog, manager })
            {
                if (pointer != 0)
                    Marshal.Release(pointer);
            }
        }
    }

    private static unsafe bool? IsIncluded(nint scope, string url)
    {
        var included = 0;
        fixed (char* text = url)
        {
            return ((delegate* unmanaged[Stdcall]<nint, char*, int*, int>)Slot(scope, ScopeIncludedInCrawlScope))(scope, text, &included) < 0
                ? null
                : included != 0;
        }
    }

    private static unsafe nint Slot(nint pointer, int index) => (*(nint**)pointer)[index];

    [LibraryImport("ole32.dll")]
    [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
    private static partial int CoCreateInstance(in Guid clsid, nint outer, uint context, in Guid iid, out nint instance);
}
