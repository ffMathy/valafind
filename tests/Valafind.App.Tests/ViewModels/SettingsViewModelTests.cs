using Valafind.App.ViewModels;
using Valafind.Core.Configuration;
using Xunit;

namespace Valafind.App.Tests.ViewModels;

public sealed class SettingsViewModelTests : IDisposable
{
    private readonly string _dataDir = Path.Combine(Path.GetTempPath(), "valafind-settings-" + Guid.NewGuid().ToString("N"));
    private readonly string? _previousDataDir = Environment.GetEnvironmentVariable("VALAFIND_DATA_DIR");

    public SettingsViewModelTests() => Environment.SetEnvironmentVariable("VALAFIND_DATA_DIR", _dataDir);

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("VALAFIND_DATA_DIR", _previousDataDir);
        try
        {
            Directory.Delete(_dataDir, recursive: true);
        }
        catch (DirectoryNotFoundException)
        {
        }
    }

    [Fact]
    public void SnapshotDetectsChangesThatNeedACoreRestart()
    {
        var s = new ValafindSettings { EmbeddingDimensions = 256, Roots = ["/a"] };
        var snap = SettingsSnapshot.Of(s);
        Assert.False(snap.RequiresCoreRestart(s));
        s.MaxCpuPercent = 50;
        Assert.False(snap.RequiresCoreRestart(s));
        s.EmbeddingDimensions = 128;
        Assert.True(snap.RequiresCoreRestart(s));
        s.EmbeddingDimensions = 256;
        s.Roots = ["/a", "/b"];
        Assert.True(snap.RequiresCoreRestart(s));
    }

    [Fact]
    public async Task SaveWritesSettingsAppliesThemAndCloses()
    {
        var settings = new ValafindSettings();
        var host = new FakeHost();
        var vm = new SettingsViewModel(settings, host);
        var closed = false;
        vm.CloseRequested += (_, _) => closed = true;

        vm.Hotkey = "Ctrl+Shift+K";
        vm.MaxCpuPercent = 45;
        vm.MaxGpuPercent = 60;
        vm.SelectedDimensions = 128;
        Assert.True(vm.ShowReindexWarning);
        vm.Roots.Add("/data/docs");
        vm.StartAtLogin = true;
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.True(closed);
        Assert.Equal("Ctrl+Shift+K", settings.Hotkey);
        Assert.Equal(45, settings.MaxCpuPercent);
        Assert.Equal(60, settings.MaxGpuPercent);
        Assert.Equal(128, settings.EmbeddingDimensions);
        Assert.Equal(["/data/docs"], settings.Roots);
        Assert.True(host.Autostart);
        Assert.NotNull(host.Applied);
        Assert.True(host.Applied!.RequiresCoreRestart(settings));
        Assert.True(File.Exists(AppPaths.SettingsFile));
        Assert.Equal(128, ValafindSettings.Load().EmbeddingDimensions);
    }

    [Fact]
    public async Task DefaultChordIsStoredAsNull()
    {
        var settings = new ValafindSettings { Hotkey = "Ctrl+K" };
        var vm = new SettingsViewModel(settings, new FakeHost());
        vm.ResetHotkeyCommand.Execute(null);
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.Null(settings.Hotkey);
    }

    [Fact]
    public void ShowsTheRunningVersion()
    {
        var vm = new SettingsViewModel(new ValafindSettings(), new FakeHost());
        Assert.Equal(Valafind.App.Updates.ReleaseVersion.Current().ToString(), vm.AppVersion);
        Assert.NotNull(Valafind.App.Updates.ReleaseVersion.TryParse(vm.AppVersion));
    }

    [Fact]
    public async Task LanguageChoiceIsSavedAndSystemDefaultIsStoredAsNull()
    {
        var settings = new ValafindSettings();
        var vm = new SettingsViewModel(settings, new FakeHost());
        Assert.Equal(string.Empty, vm.SelectedLanguage.Code);
        Assert.False(vm.ShowLanguageRestartHint);

        vm.SelectedLanguage = vm.LanguageOptions.Single(l => l.Code == "de");
        Assert.True(vm.ShowLanguageRestartHint);
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.Equal("de", settings.Language);

        var again = new SettingsViewModel(settings, new FakeHost());
        Assert.Equal("de", again.SelectedLanguage.Code);
        again.SelectedLanguage = again.LanguageOptions[0];
        await again.SaveCommand.ExecuteAsync(null);
        Assert.Null(settings.Language);
    }

    [Fact]
    public async Task FailedNewHotkeyKeepsTheWindowOpen()
    {
        var vm = new SettingsViewModel(new ValafindSettings(), new FakeHost { HotkeyError = "taken" });
        var closed = false;
        vm.CloseRequested += (_, _) => closed = true;
        vm.Hotkey = "Ctrl+Alt+J";
        await vm.SaveCommand.ExecuteAsync(null);
        Assert.False(closed);
        Assert.Equal("taken", vm.HotkeyMessage);
    }

    [Fact]
    public void ModelDetectionTextReflectsTheHost()
    {
        var host = new FakeHost { Detected = "/models/embeddinggemma-2" };
        var vm = new SettingsViewModel(new ValafindSettings(), host);
        Assert.True(vm.IsModelDetected);
        Assert.Equal("Detected: /models/embeddinggemma-2", vm.ModelDetectionText);
        host.Detected = null;
        vm = new SettingsViewModel(new ValafindSettings(), host);
        Assert.False(vm.IsModelDetected);
        Assert.StartsWith("Not found", vm.ModelDetectionText, StringComparison.Ordinal);
        Assert.Contains("/default/models/embeddinggemma-2", vm.ModelDetectionText, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Alt+Space")]
    [InlineData("Option+Shift+Space")]
    public async Task MacRejectsOptionOnlyChordsWithAClearMessage(string chord)
    {
        var settings = new ValafindSettings();
        var host = new FakeHost();
        var vm = new SettingsViewModel(settings, host, macOS: true, home: "/Users/u");
        var closed = false;
        vm.CloseRequested += (_, _) => closed = true;
        vm.Hotkey = chord;
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.False(closed);
        Assert.Null(host.Applied);              // nothing saved or applied
        Assert.Null(settings.Hotkey);
        Assert.Contains("only Option", vm.HotkeyMessage, StringComparison.Ordinal);
        Assert.Contains("⌃⌥Space", vm.HotkeyMessage, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("Ctrl+Alt+Space", true)]
    [InlineData("Cmd+Alt+K", true)]
    [InlineData("Alt+Space", false)]
    public void OptionOnlyChordsAreFineOutsideMacOs(string chord, bool mac)
    {
        var vm = new SettingsViewModel(new ValafindSettings(), new FakeHost(), macOS: mac, home: "/home/u");
        Assert.Null(vm.ValidateHotkey(chord));
    }

    [Fact]
    public void AListedHomeFolderIsNamedLikeTheDefault()
    {
        var vm = new SettingsViewModel(new ValafindSettings { Roots = ["/home/u"] }, new FakeHost(), macOS: false, home: "/home/u");
        Assert.False(vm.HasNoRoots);
        Assert.Equal("/home/u", vm.HomeFolder);
        var title = SettingsViewModel.RootTitle;
        string? Title(string root) => (string?)title.Convert([root, vm.HomeFolder], typeof(string), null, System.Globalization.CultureInfo.InvariantCulture);
        Assert.Equal("Your home folder (/home/u)", Title("/home/u"));
        Assert.Equal("Your home folder (/home/u/)", Title("/home/u/"));
        Assert.Equal("/media/u/Photos", Title("/media/u/Photos"));
    }

    [Fact]
    public void AFreshInstallListsTheDefaultFolders()
    {
        var fresh = new ValafindSettings();
        Assert.True(Valafind.App.Services.AppHost.ListDefaultFolders(fresh, foldersNeedGrant: false, "/home/u", _ => null));
        Assert.Equal(["/home/u"], fresh.Roots);

        // Windows: the locations of its own indexer, with what it leaves out of them.
        var windows = new ValafindSettings { Excludes = ["tmp"] };
        Assert.True(Valafind.App.Services.AppHost.ListDefaultFolders(windows, foldersNeedGrant: false, @"C:\Users\u",
            _ => new([@"C:\Users", @"D:\Photos"], [@"C:\Users\u\Private"])));
        Assert.Equal([@"C:\Users", @"D:\Photos"], windows.Roots);
        Assert.Equal(["tmp", @"C:\Users\u\Private"], windows.Excludes);

        var chosen = new ValafindSettings { Roots = ["/data"] };
        Assert.False(Valafind.App.Services.AppHost.ListDefaultFolders(chosen, foldersNeedGrant: false, "/home/u", _ => new(["/x"], [])));
        Assert.Equal(["/data"], chosen.Roots);

        var sandboxed = new ValafindSettings();
        Assert.False(Valafind.App.Services.AppHost.ListDefaultFolders(sandboxed, foldersNeedGrant: true, "/Users/u", _ => null));
        Assert.Empty(sandboxed.Roots);
    }

    [Fact]
    public void ListingAnExcludedFolderEndsItsExclude()
    {
        static string P(string path) => OperatingSystem.IsWindows() ? "C:" + path.Replace('/', '\\') : path;
        List<string> excludes = ["tmp", P("/users/u/private"), P("/programs")];
        List<string> Left(params string[] roots) => SettingsViewModel.ExcludesBeside(excludes, [.. roots.Select(P)]);

        Assert.Equal(excludes, Left("/users"));
        Assert.Equal(["tmp", P("/programs")], Left("/users", "/users/u/private"));
        Assert.Equal(["tmp", P("/users/u/private")], Left("/users", "/programs/mine"));
        // The whole disk is listed too: its other programs stay out.
        Assert.Equal(excludes, Left("/", "/programs/mine"));
    }

    [Fact]
    public void FoldersShowTheHomeFolderWhenNoneAreListed()
    {
        var vm = new SettingsViewModel(new ValafindSettings(), new FakeHost(), macOS: false, home: "/home/u");
        Assert.True(vm.HasNoRoots);
        Assert.Equal("Your home folder (/home/u)", vm.RootsEmptyText);
        Assert.Contains("external", vm.RootsHint, StringComparison.Ordinal);

        var raised = false;
        vm.PropertyChanged += (_, e) => raised |= e.PropertyName == nameof(SettingsViewModel.HasNoRoots);
        vm.Roots.Add("/media/u/Photos");
        Assert.True(raised);
        Assert.False(vm.HasNoRoots);
    }

    [Fact]
    public async Task InTheAppSandbox_AddedFoldersAreRememberedWithABookmark()
    {
        var settings = new ValafindSettings
        {
            Roots = ["/Users/me/Old"],
            RootBookmarks = new() { ["/Users/me/Old"] = "old-bookmark" },
        };
        var host = new FakeHost { Bookmarks = { ["/Users/me/Documents"] = "docs-bookmark" } };
        var vm = new SettingsViewModel(settings, host, macOS: true, home: "/Users/me", foldersNeedGrant: true)
        {
            PickFolderAsync = _ => Task.FromResult<string?>("/Users/me/Documents"),
        };

        vm.Roots.Clear();
        Assert.Equal("No folders yet — add the folders Valafind should search", vm.RootsEmptyText);
        Assert.Contains("App Store", vm.RootsHint, StringComparison.Ordinal);

        await vm.AddRootCommand.ExecuteAsync(null);
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.Equal(["/Users/me/Documents"], settings.Roots);
        // The removed folder's bookmark goes with it.
        Assert.Equal(new Dictionary<string, string> { ["/Users/me/Documents"] = "docs-bookmark" }, settings.RootBookmarks);
        Assert.Equal("docs-bookmark", ValafindSettings.Load().RootBookmarks["/Users/me/Documents"]);
    }

    [Fact]
    public async Task OutsideTheAppSandbox_NoBookmarksAreMade()
    {
        var settings = new ValafindSettings();
        var host = new FakeHost { Bookmarks = { ["/data/docs"] = "unexpected" } };
        var vm = new SettingsViewModel(settings, host, macOS: false, home: "/home/u")
        {
            PickFolderAsync = _ => Task.FromResult<string?>("/data/docs"),
        };

        await vm.AddRootCommand.ExecuteAsync(null);
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.Equal(["/data/docs"], settings.Roots);
        Assert.Empty(settings.RootBookmarks);
        Assert.Equal(0, host.BookmarksMade);
    }

    [Fact]
    public async Task WhenWindowsManagesStartAtLogin_TheSwitchIsReplacedAndLeftAlone()
    {
        var host = new FakeHost { ManagedBySystem = true };
        var vm = new SettingsViewModel(new ValafindSettings(), host);
        Assert.True(vm.IsStartAtLoginManagedBySystem);
        Assert.Contains("Settings › Apps › Startup", SettingsViewModel.StartAtLoginManagedText, StringComparison.Ordinal);

        vm.StartAtLogin = true;
        await vm.SaveCommand.ExecuteAsync(null);

        Assert.False(host.Autostart);
        Assert.Equal(0, host.AutostartChanges);
    }

    [Fact]
    public void ModelHintNamesTheShippedScriptAndTarget()
    {
        var vm = new SettingsViewModel(new ValafindSettings(), new FakeHost(), macOS: false, home: "/home/u");
        Assert.False(vm.IsModelDetected);
        Assert.Contains("tools", vm.ModelDetectionText, StringComparison.Ordinal);
        Assert.Contains("/opt/Valafind", vm.ModelDetectionText, StringComparison.Ordinal);
        Assert.Contains("/default/models/embeddinggemma-2", vm.ModelDetectionText, StringComparison.Ordinal);
    }

    [Fact]
    public void OpenLogFolderGoesThroughTheHost()
    {
        var host = new FakeHost();
        var vm = new SettingsViewModel(new ValafindSettings(), host);
        Assert.Equal("/data/logs", vm.LogDirectory);
        vm.OpenLogFolderCommand.Execute(null);
        Assert.Equal(1, host.LogFolderOpened);
    }

    [Fact]
    public void UpdateButtonChecksForUpdatesUntilAnUpdateIsReady()
    {
        var host = new FakeHost();
        var vm = new SettingsViewModel(new ValafindSettings(), host);
        Assert.False(vm.IsUpdateReady);
        Assert.Equal(Valafind.App.Localization.Strings.SettingsCheckForUpdates, vm.UpdateButtonText);
    }

    private sealed class FakeHost : ISettingsHost
    {
        public string? Detected { get; set; }
        public string? HotkeyError { get; init; }
        public bool Autostart { get; private set; }
        public SettingsSnapshot? Applied { get; private set; }
        public string DefaultModelDirectory => "/default/models/embeddinggemma-2";
        public string AppDirectory => "/opt/Valafind";
        public string LogDirectory => "/data/logs";
        public int LogFolderOpened { get; private set; }
        public void OpenLogFolder() => LogFolderOpened++;
        public int RestartsToUpdate { get; private set; }
        public void RestartToUpdate() => RestartsToUpdate++;
        public string? DetectModel() => Detected;
        public bool IsAutostartEnabled() => Autostart;
        public int AutostartChanges { get; private set; }
        public void SetAutostartEnabled(bool enabled)
        {
            Autostart = enabled;
            AutostartChanges++;
        }
        public bool ManagedBySystem { get; init; }
        public bool IsAutostartManagedBySystem => ManagedBySystem;
        public Dictionary<string, string> Bookmarks { get; } = [];
        public int BookmarksMade { get; private set; }
        public string? RememberFolderAccess(string path)
        {
            BookmarksMade++;
            return Bookmarks.GetValueOrDefault(path);
        }
        public async Task<string?> ApplyAsync(SettingsSnapshot before, ValafindSettings after)
        {
            Applied = before;
            await Task.Yield();
            return HotkeyError;
        }
    }
}
