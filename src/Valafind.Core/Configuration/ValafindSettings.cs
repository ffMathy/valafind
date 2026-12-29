using System.Text.Json;
using System.Text.Json.Serialization;

namespace Valafind.Core.Configuration;

/// <summary>User settings, persisted as JSON in <see cref="AppPaths.SettingsFile"/>.</summary>
public sealed class ValafindSettings
{
    /// <summary>Global hotkey in "Modifier+Modifier+Key" form, e.g. "Ctrl+Alt+Space", "Alt+Space", "Super+Space".
    /// Null = platform default (see <see cref="DefaultHotkey"/>).</summary>
    public string? Hotkey { get; set; }

    /// <summary>Directories to index. Empty = the user's home directory (nothing in the macOS App Sandbox, which
    /// allows only folders the user picked). The first start lists the default: the locations of Windows' own indexer
    /// on Windows (<see cref="Platform.WindowsSearchScope"/>), the home directory elsewhere.</summary>
    public List<string> Roots { get; set; } = [];

    /// <summary>macOS App Sandbox only: a security-scoped bookmark (base64) for each folder in <see cref="Roots"/>,
    /// keyed by its path. The sandbox forgets the folders a user picked when the app quits; these bring them back.</summary>
    public Dictionary<string, string> RootBookmarks { get; set; } = [];

    /// <summary>Extra absolute paths or directory names to skip (in addition to built-in excludes). On Windows the first
    /// start adds what Windows' own indexer leaves out of its locations.</summary>
    public List<string> Excludes { get; set; } = [];

    /// <summary>Whole-machine CPU budget (percent). Indexing speeds up or slows down to keep total CPU just under it
    /// (<see cref="Indexing.IndexingPace"/>); it never pauses for CPU, it only slows down.</summary>
    public double MaxCpuPercent { get; set; } = 30;

    /// <summary>Disk busy-time budget (percent), steered like <see cref="MaxCpuPercent"/>: indexing slows down to keep
    /// disk activity just under it and never pauses for it.</summary>
    public double MaxDiskBusyPercent { get; set; } = 25;

    /// <summary>GPU utilisation budget (percent), steered like <see cref="MaxCpuPercent"/> while the embedding model
    /// runs on the GPU: indexing slows down to keep the busiest GPU just under it and never pauses for it.</summary>
    public double MaxGpuPercent { get; set; } = 30;

    public bool PauseOnBattery { get; set; } = true;

    public bool UserPaused { get; set; }

    /// <summary>Matryoshka output size: 768, 512, 256 or 128. Changing it re-embeds everything.</summary>
    public int EmbeddingDimensions { get; set; } = 768;

    /// <summary>Run the embedding model on the GPU when one is usable (WebGPU: D3D12, Vulkan or Metal), else the CPU.
    /// Off: always the CPU. Takes effect on the next start.</summary>
    public bool UseGpu { get; set; } = true;

    /// <summary>UI language as a culture name ("de", "zh-Hans", …). Null = the operating system's language.</summary>
    public string? Language { get; set; }

    /// <summary>Download and install new releases from GitHub automatically (the app's only network access).</summary>
    public bool AutomaticUpdates { get; set; } = true;

    /// <summary>Ctrl+Alt+Space (⌃⌥Space on macOS) everywhere. Deliberately not ⌥Space (macOS 15+ refuses Option-only
    /// hotkeys), Super+Space (GNOME's input-source switch), Alt+Space (Windows window menu, KRunner) or Cmd+Space (Spotlight).</summary>
    [JsonIgnore]
    public static string DefaultHotkey => "Ctrl+Alt+Space";

    [JsonIgnore]
    public string EffectiveHotkey => string.IsNullOrWhiteSpace(Hotkey) ? DefaultHotkey : Hotkey;

    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static ValafindSettings Load(string? path = null)
    {
        path ??= AppPaths.SettingsFile;
        try
        {
            if (File.Exists(path))
                return JsonSerializer.Deserialize<ValafindSettings>(File.ReadAllText(path), JsonOptions) ?? new();
        }
        catch (Exception e) when (e is IOException or JsonException or UnauthorizedAccessException)
        {
            // Corrupt or unreadable settings fall back to defaults; the file is rewritten on next save.
        }
        return new();
    }

    public void Save(string? path = null)
    {
        path ??= AppPaths.SettingsFile;
        AppPaths.EnsurePrivateDirectory(Path.GetDirectoryName(path)!);
        var tmp = path + ".tmp";
        using (var stream = new FileStream(tmp, AppPaths.PrivateFileOptions(FileMode.Create, FileAccess.Write, FileShare.None)))
        using (var writer = new StreamWriter(stream))
            writer.Write(JsonSerializer.Serialize(this, JsonOptions));
        AppPaths.TightenToOwner(tmp); // FileMode.Create keeps the mode of a leftover .tmp file.
        File.Move(tmp, path, overwrite: true);
    }
}
