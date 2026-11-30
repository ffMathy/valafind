using System.Globalization;
using CommunityToolkit.Mvvm.ComponentModel;
using Valafind.Core.Abstractions;
using Valafind.Core.Indexing;
using Valafind.App.Localization;

namespace Valafind.App.ViewModels;

/// <summary>Visual tone of the indexing state (drives colours).</summary>
public enum StatusTone
{
    /// <summary>Neutral / starting.</summary>
    Neutral,
    /// <summary>Indexing or up to date.</summary>
    Good,
    /// <summary>Throttled by system pressure or battery.</summary>
    Busy,
    /// <summary>Paused by the user.</summary>
    Paused,
    /// <summary>Model unavailable.</summary>
    Error,
}

/// <summary>Indexed-file count of one group of file kinds ("PDFs 312"), shown in the index panel.</summary>
public sealed partial class KindCountViewModel : ObservableObject
{
    internal KindCountViewModel(string label, params FileKind[] kinds)
    {
        Label = label;
        Kinds = kinds;
    }

    /// <summary>Group caption ("PDFs").</summary>
    public string Label { get; }

    /// <summary>Kinds counted in this group (groups do not overlap).</summary>
    internal IReadOnlyList<FileKind> Kinds { get; }

    /// <summary>Indexed files in this group.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasFiles))]
    public partial long Count { get; private set; }

    /// <summary>"1,204".</summary>
    [ObservableProperty] public partial string CountText { get; private set; } = "0";

    /// <summary>True when at least one file of the group is indexed (empty groups are hidden).</summary>
    public bool HasFiles => Count > 0;

    internal void Update(IReadOnlyDictionary<FileKind, long> counts)
    {
        long n = 0;
        foreach (var kind in Kinds)
            n += counts.TryGetValue(kind, out var c) ? c : 0;
        Count = n;
        CountText = DisplayFormat.Count(n);
    }

    /// <summary>The groups in display order: the filter chips' categories, made disjoint, plus media and other.</summary>
    internal static IReadOnlyList<KindCountViewModel> CreateDefaults() =>
    [
        new(Strings.FilterDocuments, FileKind.Document, FileKind.Text),
        new(Strings.FilterPdfs, FileKind.Pdf),
        new(Strings.FilterSpreadsheets, FileKind.Spreadsheet),
        new(Strings.FilterSlides, FileKind.Presentation),
        new(Strings.FilterMail, FileKind.Mail),
        new(Strings.FilterCode, FileKind.Code, FileKind.Notebook),
        new(Strings.FilterImages, FileKind.Image),
        new(Strings.GroupMedia, FileKind.Audio, FileKind.Video),
        new(Strings.GroupOther, FileKind.Other, FileKind.Archive),
    ];
}

/// <summary>Where a stage of the open phase stands.</summary>
public enum StageStatus
{
    /// <summary>Every file of the stage is done.</summary>
    Done,
    /// <summary>The stage the running phase is on.</summary>
    Now,
    /// <summary>The stage the phase is on, while indexing is paused.</summary>
    Paused,
    /// <summary>The stage after the one the phase is on.</summary>
    Next,
    /// <summary>Later, or the phase has not started.</summary>
    Queued,
}

/// <summary>One stage (documents, pictures, audio or video) of the open phase, shown as a card in the index panel.</summary>
public sealed partial class StageViewModel : ObservableObject
{
    internal StageViewModel(int index, string name)
    {
        Name = name;
        StepText = Loc.Format(Strings.IndexStageOf, (index + 1).ToString(CultureInfo.CurrentCulture));
        IsFirst = index == 0;
    }

    /// <summary>"Documents".</summary>
    public string Name { get; }

    /// <summary>"Stage 1 of 4".</summary>
    public string StepText { get; }

    /// <summary>The first stage (no arrow before it).</summary>
    public bool IsFirst { get; }

    /// <summary>Where the stage stands.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsDone), nameof(IsNow), nameof(IsPaused), nameof(IsLater), nameof(IsCurrent))]
    public partial StageStatus Status { get; private set; } = StageStatus.Queued;

    /// <summary>Status flags for style classes.</summary>
    public bool IsDone => Status == StageStatus.Done;
    /// <inheritdoc cref="IsDone"/>
    public bool IsNow => Status == StageStatus.Now;
    /// <inheritdoc cref="IsDone"/>
    public bool IsPaused => Status == StageStatus.Paused;
    /// <inheritdoc cref="IsDone"/>
    public bool IsLater => Status is StageStatus.Next or StageStatus.Queued;
    /// <summary>The stage the phase is on, running or paused.</summary>
    public bool IsCurrent => Status is StageStatus.Now or StageStatus.Paused;

    /// <summary>"Done", "Indexing now", "Paused", "Up next" or "Queued".</summary>
    [ObservableProperty] public partial string StatusText { get; private set; } = Strings.IndexStageQueued;

    /// <summary>The done count ("16").</summary>
    [ObservableProperty] public partial string DoneText { get; private set; } = "0";

    /// <summary>The count's words before the done number (empty in English).</summary>
    [ObservableProperty] public partial string CountBeforeText { get; private set; } = string.Empty;

    /// <summary>The count's words after the done number: " of 26" (" of 26+" while the walk is still counting).</summary>
    [ObservableProperty] public partial string CountAfterText { get; private set; } = string.Empty;

    /// <summary>"16 of 26".</summary>
    [ObservableProperty] public partial string CountsText { get; private set; } = string.Empty;

    /// <summary>"61%".</summary>
    [ObservableProperty] public partial string PercentText { get; private set; } = string.Empty;

    /// <summary>Progress 0..1.</summary>
    [ObservableProperty] public partial double Fraction { get; private set; }

    /// <summary>"3 of 12 from the cloud", or empty without online-only files.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCloud))]
    public partial string CloudText { get; private set; } = string.Empty;

    /// <summary>The stage handed online-only files to the cloud.</summary>
    public bool HasCloud => CloudText.Length > 0;

    /// <summary>Tooltip (the Documents stage counts the indexed files by type).</summary>
    [ObservableProperty] public partial string? ToolTip { get; set; }

    /// <summary>The words of a "{0} of {1}" text before and after its {0}, with {1} filled in, so {0} can be styled.</summary>
    internal static (string Before, string After) AroundFirst(string format, string second)
    {
        var (before, after) = Loc.Split(format);
        return (Loc.Format(before, string.Empty, second), Loc.Format(after, string.Empty, second));
    }

    internal void Update(StageProgress progress, StageStatus status, bool counting)
    {
        Status = status;
        StatusText = status switch
        {
            StageStatus.Done => Strings.IndexStageDone,
            StageStatus.Now => Strings.IndexStageNow,
            StageStatus.Paused => Strings.IndexStagePaused,
            StageStatus.Next => Strings.IndexStageNext,
            _ => Strings.IndexStageQueued,
        };
        var total = DisplayFormat.Count(progress.Total) + (counting ? "+" : string.Empty);
        DoneText = DisplayFormat.Count(progress.Done);
        CountsText = Loc.Format(Strings.IndexCountOf, DoneText, total);
        (CountBeforeText, CountAfterText) = AroundFirst(Strings.IndexCountOf, total);
        Fraction = progress.Total > 0 ? Math.Clamp((double)progress.Done / progress.Total, 0, 1) : status == StageStatus.Done ? 1 : 0;
        PercentText = DisplayFormat.Percent(Fraction);
        CloudText = progress.CloudTotal > 0
            ? Loc.Format(Strings.IndexStageCloud, DisplayFormat.Count(progress.CloudDone), DisplayFormat.Count(progress.CloudTotal))
            : string.Empty;
    }
}

/// <summary>UI projection of <see cref="IndexStatus"/>: texts, progress fractions and pressure meters.</summary>
public sealed partial class IndexStatusViewModel : ObservableObject
{
    /// <summary>Disk throughput that fills the disk meter when the OS cannot report busy time.</summary>
    internal const double DiskMeterFullScaleBytesPerSecond = 150d * 1024 * 1024;

    /// <summary>Creates a projection of <see cref="IndexStatus.Initial"/>.</summary>
    public IndexStatusViewModel() => Update(IndexStatus.Initial, 30, 25);

    /// <summary>Latest raw status.</summary>
    [ObservableProperty] public partial IndexStatus Raw { get; private set; } = IndexStatus.Initial;

    /// <summary>"Indexing paused — system busy", "Indexing in the background", "Up to date", …</summary>
    [ObservableProperty] public partial string StateText { get; private set; } = string.Empty;

    /// <summary>Short state for the Linux pressure card ("Paused — system busy").</summary>
    [ObservableProperty] public partial string ShortStateText { get; private set; } = string.Empty;

    /// <summary>Colour tone of the state.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsToneGood), nameof(IsToneBusy), nameof(IsTonePaused), nameof(IsToneError), nameof(IsToneNeutral), nameof(IsActive))]
    public partial StatusTone Tone { get; private set; }

    /// <summary>Tone flags for style classes.</summary>
    public bool IsToneGood => Tone == StatusTone.Good;
    /// <inheritdoc cref="IsToneGood"/>
    public bool IsToneBusy => Tone == StatusTone.Busy;
    /// <inheritdoc cref="IsToneGood"/>
    public bool IsTonePaused => Tone == StatusTone.Paused;
    /// <inheritdoc cref="IsToneGood"/>
    public bool IsToneError => Tone == StatusTone.Error;
    /// <inheritdoc cref="IsToneGood"/>
    public bool IsToneNeutral => Tone == StatusTone.Neutral;

    /// <summary>Neither paused nor in error (starting, indexing or up to date).</summary>
    public bool IsActive => !IsPaused && Tone != StatusTone.Error;

    /// <summary>Paused for any reason (system busy, battery, user).</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsActive))]
    public partial bool IsPaused { get; private set; }

    /// <summary>Paused by the user (tray / launcher toggle). Mirrors the persisted setting pushed through
    /// <see cref="SetUserPaused"/>, not the indexer's state, so the tray and launcher toggles always agree with their
    /// captions, also while the Core is starting or the model is unavailable.</summary>
    [ObservableProperty] public partial bool IsUserPaused { get; private set; }

    /// <summary>Sets the user-pause flag (the persisted setting) and updates the captions that depend on it.</summary>
    public void SetUserPaused(bool paused)
    {
        IsUserPaused = paused;
        ResumeActionText = paused ? Strings.Resume : Strings.IndexNow;
        PauseMenuText = paused ? Strings.ResumeIndexing : Strings.PauseIndexing;
    }

    /// <summary>All phases done.</summary>
    [ObservableProperty] public partial bool IsUpToDate { get; private set; }

    /// <summary>True while some files are still waiting to be indexed, so a search can miss them: indexing is running
    /// or paused and less than all of the known files are searchable. Not while starting (the index from the last run
    /// may well be complete) nor while the model is unavailable (nothing can be searched).</summary>
    [ObservableProperty] public partial bool IsIncomplete { get; private set; }

    /// <summary>Tooltip of the discreet "up to date" indicator shown instead of the index panel.</summary>
    [ObservableProperty] public partial string UpToDateDetail { get; private set; } = string.Empty;

    /// <summary>Phase 1 progress 0..1.</summary>
    [ObservableProperty] public partial double FrequentFraction { get; private set; }

    /// <summary>"6,214 / 6,214".</summary>
    [ObservableProperty] public partial string FrequentText { get; private set; } = string.Empty;

    /// <summary>"6,214 / 6,214 files".</summary>
    [ObservableProperty] public partial string FrequentFilesText { get; private set; } = string.Empty;

    /// <summary>"Frequent" when phase 1 is done, otherwise "Frequent 52%".</summary>
    [ObservableProperty] public partial string FrequentShortText { get; private set; } = string.Empty;

    /// <summary>Phase 1 finished.</summary>
    [ObservableProperty] public partial bool IsFrequentComplete { get; private set; }

    /// <summary>Phase 2 progress 0..1.</summary>
    [ObservableProperty] public partial double AllFraction { get; private set; }

    /// <summary>"41%".</summary>
    [ObservableProperty] public partial string AllPercentText { get; private set; } = string.Empty;

    /// <summary>"182,930 of 446,120" ("+" while discovery is still counting).</summary>
    [ObservableProperty] public partial string AllCountText { get; private set; } = string.Empty;

    /// <summary>"41% · 182,930 of 446,120".</summary>
    [ObservableProperty] public partial string AllSummaryText { get; private set; } = string.Empty;

    /// <summary>"182,930 of 446,120 · paused" (Linux card caption).</summary>
    [ObservableProperty] public partial string AllCaptionText { get; private set; } = string.Empty;

    /// <summary>Share of all known files that are searchable, 0..1.</summary>
    [ObservableProperty] public partial double SearchableFraction { get; private set; }

    /// <summary>True once a pressure sample is available.</summary>
    [ObservableProperty] public partial bool HasPressure { get; private set; }

    /// <summary>CPU meter 0..1.</summary>
    [ObservableProperty] public partial double CpuFraction { get; private set; }

    /// <summary>"78%".</summary>
    [ObservableProperty] public partial string CpuText { get; private set; } = "—";

    /// <summary>CPU above the user's limit.</summary>
    [ObservableProperty] public partial bool IsCpuHigh { get; private set; }

    /// <summary>Where the CPU meter's target marker sits, 0..1: the level indexing steers whole-machine CPU towards
    /// (a little under the limit, <see cref="IndexingPace.TargetFor"/>). NaN hides it.</summary>
    [ObservableProperty] public partial double CpuTargetFraction { get; private set; } = double.NaN;

    /// <summary>"Target 27%" (tooltip of the CPU meter).</summary>
    [ObservableProperty] public partial string CpuTargetText { get; private set; } = string.Empty;

    /// <summary>The disk meter's target marker, 0..1; NaN (hidden) when the meter shows throughput rather than busy
    /// time, since the target is a busy-time percentage.</summary>
    [ObservableProperty] public partial double DiskTargetFraction { get; private set; } = double.NaN;

    /// <summary>"Target 22%" (tooltip of the disk meter), empty without a marker.</summary>
    [ObservableProperty] public partial string DiskTargetText { get; private set; } = string.Empty;

    /// <summary>Disk meter 0..1 (busy time when known, otherwise throughput scaled).</summary>
    [ObservableProperty] public partial double DiskFraction { get; private set; }

    /// <summary>"92 MB/s" or "35%".</summary>
    [ObservableProperty] public partial string DiskText { get; private set; } = "—";

    /// <summary>Disk above the user's limit.</summary>
    [ObservableProperty] public partial bool IsDiskHigh { get; private set; }

    /// <summary>True when the platform reports GPU utilisation, so the GPU meter is shown.</summary>
    [ObservableProperty] public partial bool HasGpu { get; private set; }

    /// <summary>GPU meter 0..1 (the busiest GPU).</summary>
    [ObservableProperty] public partial double GpuFraction { get; private set; }

    /// <summary>"42%".</summary>
    [ObservableProperty] public partial string GpuText { get; private set; } = "—";

    /// <summary>GPU above the user's limit.</summary>
    [ObservableProperty] public partial bool IsGpuHigh { get; private set; }

    /// <summary>The GPU meter's target marker, 0..1 (a little under the GPU limit); NaN hides it.</summary>
    [ObservableProperty] public partial double GpuTargetFraction { get; private set; } = double.NaN;

    /// <summary>"Target 27%" (tooltip of the GPU meter), empty without a marker.</summary>
    [ObservableProperty] public partial string GpuTargetText { get; private set; } = string.Empty;

    /// <summary>Compact one-liner for the macOS footer: "Indexing in the background 41%".</summary>
    [ObservableProperty] public partial string CompactText { get; private set; } = string.Empty;

    /// <summary>Whether the Linux "paused" banner is shown.</summary>
    [ObservableProperty] public partial bool ShowBanner { get; private set; }

    /// <summary>Banner title, e.g. "Indexing paused while the system is busy".</summary>
    [ObservableProperty] public partial string BannerTitle { get; private set; } = string.Empty;

    /// <summary>Banner detail, e.g. "41% of your files are searchable".</summary>
    [ObservableProperty] public partial string BannerDetail { get; private set; } = string.Empty;

    /// <summary>Banner/strip action caption: "Index Now" or "Resume".</summary>
    [ObservableProperty] public partial string ResumeActionText { get; private set; } = Strings.IndexNow;

    /// <summary>Tray menu caption: "Pause indexing" / "Resume indexing".</summary>
    [ObservableProperty] public partial string PauseMenuText { get; private set; } = Strings.PauseIndexing;

    /// <summary>Indexed files per type group, in display order (updated in place).</summary>
    public IReadOnlyList<KindCountViewModel> KindCounts { get; } = KindCountViewModel.CreateDefaults();

    /// <summary>True once any file is indexed, so the per-type row has something to show.</summary>
    [ObservableProperty] public partial bool HasKindCounts { get; private set; }

    /// <summary>"Documents 1,204 · PDFs 312 · …" (tooltips).</summary>
    [ObservableProperty] public partial string KindCountsText { get; private set; } = string.Empty;

    /// <summary>The open phase's stages, in the index order (updated in place).</summary>
    public IReadOnlyList<StageViewModel> Stages { get; } =
    [
        new(0, Strings.IndexStageDocuments),
        new(1, Strings.IndexStagePictures),
        new(2, Strings.IndexStageAudio),
        new(3, Strings.IndexStageVideo),
    ];

    /// <summary>Phase 1's tab is open (Phase 1 is not complete yet); otherwise Phase 2's.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPhase2Open), nameof(IsPhase2Later))]
    public partial bool IsPhase1Open { get; private set; } = true;

    /// <summary>Phase 2's tab is open.</summary>
    public bool IsPhase2Open => !IsPhase1Open;

    /// <summary>Phase 2 has not started (its tab shows a grey ring).</summary>
    public bool IsPhase2Later => IsPhase1Open;

    /// <summary>Phase 1's tab caption: "1,206 of 1,946 · 61%", or "· done" once complete.</summary>
    [ObservableProperty] public partial string FrequentCaptionText { get; private set; } = string.Empty;

    /// <summary>The open phase's line: "The files you use most, kind by kind."</summary>
    [ObservableProperty] public partial string PhaseIntroText { get; private set; } = string.Empty;

    /// <summary>The open phase handed online-only files to the cloud, so the cloud strip shows.</summary>
    [ObservableProperty] public partial bool HasCloud { get; private set; }

    /// <summary>"3 of 12 online-only files indexed".</summary>
    [ObservableProperty] public partial string CloudCountText { get; private set; } = string.Empty;

    /// <summary>The indexed number of <see cref="CloudCountText"/> ("3"), shown in bold.</summary>
    [ObservableProperty] public partial string CloudDoneText { get; private set; } = string.Empty;

    /// <summary>The words of <see cref="CloudCountText"/> before the indexed number (empty in English).</summary>
    [ObservableProperty] public partial string CloudBeforeText { get; private set; } = string.Empty;

    /// <summary>The words of <see cref="CloudCountText"/> after the indexed number (" of 12 online-only files indexed").</summary>
    [ObservableProperty] public partial string CloudAfterText { get; private set; } = string.Empty;

    /// <summary>Online-only files indexed, 0..1.</summary>
    [ObservableProperty] public partial double CloudFraction { get; private set; }

    /// <summary>"5 on this device for now", empty when none are on the disk.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(HasCloudOnDevice))]
    public partial string CloudOnDeviceText { get; private set; } = string.Empty;

    /// <summary>Some online-only files are on the disk right now.</summary>
    public bool HasCloudOnDevice => CloudOnDeviceText.Length > 0;

    /// <summary>Which phase's tab is open: Phase 1 until it is complete, then Phase 2.</summary>
    internal static IndexPhase OpenPhase(IndexStatus status) =>
        IsFrequentDone(status) ? IndexPhase.All : IndexPhase.Frequent;

    private static bool IsFrequentDone(IndexStatus status) =>
        status.FrequentTotal > 0 ? status.FrequentDone >= status.FrequentTotal : status.Phase > IndexPhase.Frequent;

    /// <summary>The open phase's stage statuses, as the index panel shows them.</summary>
    internal static StageStatus[] StageStatuses(IndexStatus status)
    {
        var open = OpenPhase(status);
        var stages = open == IndexPhase.Frequent ? status.FrequentStages : status.AllStages;
        // The stage the phase is on: the one the running pass reports, else the first that is not done.
        int? on = status.Phase == open && status.Stage is { } reported ? reported : null;
        if (on is null)
        {
            for (var i = 0; i < stages.Count; i++)
            {
                if (stages[i].Done < stages[i].Total)
                {
                    on = i;
                    break;
                }
            }
        }
        // No stage left to do: done once the phase is complete; a phase that has found nothing yet is queued.
        var phaseComplete = open == IndexPhase.All
            && (status.State == IndexingState.UpToDate || (status.DiscoveryComplete && status.AllDone >= status.AllTotal));
        var current = status.State switch
        {
            IndexingState.Running => StageStatus.Now,
            IndexingState.PausedByUser or IndexingState.PausedSystemBusy or IndexingState.PausedOnBattery => StageStatus.Paused,
            _ => StageStatus.Queued,
        };
        var statuses = new StageStatus[stages.Count];
        for (var i = 0; i < statuses.Length; i++)
        {
            statuses[i] = on is not { } n ? (phaseComplete ? StageStatus.Done : StageStatus.Queued)
                : i < n ? StageStatus.Done
                : i == n ? current
                : i == n + 1 ? StageStatus.Next
                : StageStatus.Queued;
        }
        return statuses;
    }

    /// <summary>Recomputes every projected value from <paramref name="status"/>.</summary>
    /// <param name="status">Raw status from the indexing service.</param>
    /// <param name="maxCpuPercent">User CPU threshold (for "high" colouring).</param>
    /// <param name="maxDiskBusyPercent">User disk threshold.</param>
    /// <param name="maxGpuPercent">User GPU threshold.</param>
    public void Update(IndexStatus status, double maxCpuPercent, double maxDiskBusyPercent, double maxGpuPercent = 100)
    {
        ArgumentNullException.ThrowIfNull(status);
        Raw = status;
        var inv = CultureInfo.InvariantCulture;

        // Phase progress.
        IsFrequentComplete = status.FrequentTotal > 0 ? status.FrequentDone >= status.FrequentTotal : status.Phase > IndexPhase.Frequent;
        FrequentFraction = status.FrequentTotal > 0 ? Math.Clamp((double)status.FrequentDone / status.FrequentTotal, 0, 1) : (IsFrequentComplete ? 1 : 0);
        FrequentText = DisplayFormat.Count(status.FrequentDone) + " / " + DisplayFormat.Count(status.FrequentTotal);
        FrequentFilesText = Loc.Format(Strings.IndexFilesCount, FrequentText);

        FrequentShortText = IsFrequentComplete ? Strings.IndexFrequent : Loc.Format(Strings.IndexFrequentPercent, DisplayFormat.Percent(FrequentFraction));

        AllFraction = status.AllTotal > 0 ? Math.Clamp((double)status.AllDone / status.AllTotal, 0, 1) : 0;
        if (status.State == IndexingState.UpToDate)
            AllFraction = 1;
        AllPercentText = DisplayFormat.Percent(AllFraction);
        AllCountText = Loc.Format(Strings.IndexCountOf, DisplayFormat.Count(status.AllDone), DisplayFormat.Count(status.AllTotal) + (status.DiscoveryComplete ? string.Empty : "+"));
        AllSummaryText = AllPercentText + " · " + AllCountText;

        // Indexed files per type.
        var parts = new List<string>(KindCounts.Count);
        foreach (var group in KindCounts)
        {
            group.Update(status.IndexedByKind);
            if (group.HasFiles)
                parts.Add(group.Label + " " + group.CountText);
        }
        HasKindCounts = parts.Count > 0;
        KindCountsText = string.Join(" · ", parts);

        // Tabs, stages and the cloud strip of the open phase.
        var open = OpenPhase(status);
        IsPhase1Open = open == IndexPhase.Frequent;
        FrequentCaptionText = Loc.Format(Strings.IndexCountOf, DisplayFormat.Count(status.FrequentDone), DisplayFormat.Count(status.FrequentTotal))
            + " · " + (IsFrequentComplete ? Strings.PhaseDone : DisplayFormat.Percent(FrequentFraction));
        PhaseIntroText = IsPhase1Open ? Strings.IndexPhase1Intro
            : status.RecheckWalked is { } looked
                ? Loc.Format(Strings.IndexPhase2Checking, DisplayFormat.Count(looked), DisplayFormat.Count(status.AllTotal))
                : Strings.IndexPhase2Intro;
        var stages = IsPhase1Open ? status.FrequentStages : status.AllStages;
        var statuses = StageStatuses(status);
        var counting = !IsPhase1Open && status.Phase == IndexPhase.All && !status.DiscoveryComplete;
        long cloudDone = 0, cloudTotal = 0;
        for (var i = 0; i < Stages.Count && i < stages.Count; i++)
        {
            Stages[i].Update(stages[i], statuses[i], counting);
            cloudDone += stages[i].CloudDone;
            cloudTotal += stages[i].CloudTotal;
        }
        Stages[0].ToolTip = HasKindCounts ? KindCountsText : null;
        HasCloud = cloudTotal > 0;
        CloudFraction = cloudTotal > 0 ? Math.Clamp((double)cloudDone / cloudTotal, 0, 1) : 0;
        CloudDoneText = DisplayFormat.Count(cloudDone);
        CloudCountText = Loc.Format(Strings.IndexCloudCount, CloudDoneText, DisplayFormat.Count(cloudTotal));
        (CloudBeforeText, CloudAfterText) = StageViewModel.AroundFirst(Strings.IndexCloudCount, DisplayFormat.Count(cloudTotal));
        CloudOnDeviceText = HasCloud && status.CloudOnDevice > 0
            ? Loc.Format(Strings.IndexCloudOnDevice, DisplayFormat.Count(status.CloudOnDevice))
            : string.Empty;

        var done = status.FrequentDone + status.AllDone;
        var total = status.FrequentTotal + status.AllTotal;
        SearchableFraction = status.State == IndexingState.UpToDate ? 1 : total > 0 ? Math.Clamp((double)done / total, 0, 1) : 0;

        // Pressure.
        var sample = status.LastSample;
        HasPressure = sample is not null;
        if (sample is not null)
        {
            CpuFraction = Math.Clamp(sample.CpuPercent / 100, 0, 1);
            CpuText = Math.Round(Math.Clamp(sample.CpuPercent, 0, 100)).ToString("0", inv) + "%";
            IsCpuHigh = sample.CpuPercent > maxCpuPercent;
            var cpuTarget = IndexingPace.TargetFor(maxCpuPercent);
            CpuTargetFraction = cpuTarget / 100;
            CpuTargetText = Loc.Format(Strings.IndexTargetTooltip, DisplayFormat.Percent(cpuTarget / 100));
            if (sample.DiskBytesPerSecond is { } bps)
                DiskText = DisplayFormat.Throughput(bps);
            else if (sample.DiskBusyPercent is { } busyText)
                DiskText = Math.Round(busyText).ToString("0", inv) + "%";
            else
                DiskText = "—";
            DiskFraction = sample.DiskBusyPercent is { } busy
                ? Math.Clamp(busy / 100, 0, 1)
                : sample.DiskBytesPerSecond is { } b ? Math.Clamp(b / DiskMeterFullScaleBytesPerSecond, 0, 1) : 0;
            IsDiskHigh = sample.DiskBusyPercent is { } db && db > maxDiskBusyPercent;
            // The meter shows busy time when known (then the target applies), throughput otherwise.
            var diskTarget = IndexingPace.TargetFor(maxDiskBusyPercent);
            DiskTargetFraction = sample.DiskBusyPercent is not null ? diskTarget / 100 : double.NaN;
            DiskTargetText = sample.DiskBusyPercent is not null ? Loc.Format(Strings.IndexTargetTooltip, DisplayFormat.Percent(diskTarget / 100)) : string.Empty;
            HasGpu = sample.GpuPercent is not null;
            var gpu = Math.Clamp(sample.GpuPercent ?? 0, 0, 100);
            GpuFraction = gpu / 100;
            GpuText = HasGpu ? Math.Round(gpu).ToString("0", inv) + "%" : "—";
            IsGpuHigh = HasGpu && gpu > maxGpuPercent;
            var gpuTarget = IndexingPace.TargetFor(maxGpuPercent);
            GpuTargetFraction = HasGpu ? gpuTarget / 100 : double.NaN;
            GpuTargetText = HasGpu ? Loc.Format(Strings.IndexTargetTooltip, DisplayFormat.Percent(gpuTarget / 100)) : string.Empty;
        }
        else
        {
            CpuFraction = DiskFraction = GpuFraction = 0;
            CpuText = DiskText = GpuText = "—";
            IsCpuHigh = IsDiskHigh = IsGpuHigh = HasGpu = false;
            CpuTargetFraction = DiskTargetFraction = GpuTargetFraction = double.NaN;
            CpuTargetText = DiskTargetText = GpuTargetText = string.Empty;
        }

        // State.
        IsPaused = status.State is IndexingState.PausedByUser or IndexingState.PausedSystemBusy or IndexingState.PausedOnBattery;
        IsUpToDate = status.State == IndexingState.UpToDate;
        UpToDateDetail = Loc.Format(Strings.IndexUpToDateDetail, DisplayFormat.Count(status.AllDone))
            + (HasKindCounts ? Environment.NewLine + KindCountsText : string.Empty);
        (StateText, ShortStateText, Tone) = status.State switch
        {
            IndexingState.Starting => (Strings.StatePreparing, Strings.StateStarting, StatusTone.Neutral),
            IndexingState.Running => (Strings.StateIndexingInBackground, Strings.StateIndexingInBackground, StatusTone.Good),
            IndexingState.PausedSystemBusy => (Strings.StatePausedSystemBusy, Strings.StatePausedSystemBusyShort, StatusTone.Busy),
            IndexingState.PausedOnBattery => (Strings.StatePausedOnBattery, Strings.StatePausedOnBatteryShort, StatusTone.Busy),
            IndexingState.PausedByUser => (Strings.StatePaused, Strings.StatePausedByYou, StatusTone.Paused),
            IndexingState.UpToDate => (Strings.UpToDate, Strings.UpToDate, StatusTone.Good),
            IndexingState.ModelUnavailable => (Strings.StateModelUnavailable, Strings.StateModelUnavailableShort, StatusTone.Error),
            _ => (status.State.ToString(), status.State.ToString(), StatusTone.Neutral),
        };

        var phaseWord = status.State switch
        {
            IndexingState.UpToDate => Strings.PhaseDone,
            // After Phase 2, new files the watcher found are indexed as part of it; a quiet re-walk checks for changes.
            IndexingState.Running => status.Phase switch
            {
                IndexPhase.All => Strings.PhaseIndexing,
                IndexPhase.Incremental when status.AllDone < status.AllTotal => Strings.PhaseIndexing,
                IndexPhase.Incremental when status.RecheckWalked is not null => Strings.PhaseChecking,
                IndexPhase.Incremental => Strings.PhaseUpdating,
                _ => Strings.PhaseQueued,
            },
            IndexingState.Starting => Strings.PhaseQueued,
            IndexingState.ModelUnavailable => Strings.PhaseStopped,
            _ => Strings.PhasePaused,
        };
        AllCaptionText = AllCountText + " · " + phaseWord;

        CompactText = status.State switch
        {
            IndexingState.UpToDate => Strings.IndexUpToDate,
            IndexingState.Running => Loc.Format(Strings.StateIndexingInBackgroundPercent, DisplayFormat.Percent(SearchableFraction)),
            IndexingState.Starting => Strings.StatePreparingShort,
            _ => StateText + " · " + DisplayFormat.Percent(SearchableFraction),
        };

        IsIncomplete = status.State is not (IndexingState.UpToDate or IndexingState.Starting or IndexingState.ModelUnavailable)
            && SearchableFraction < 1;

        ShowBanner = IsPaused;
        BannerTitle = status.State switch
        {
            IndexingState.PausedSystemBusy => Strings.BannerPausedSystemBusy,
            IndexingState.PausedOnBattery => Strings.BannerPausedOnBattery,
            IndexingState.PausedByUser => Strings.StatePaused,
            _ => string.Empty,
        };
        BannerDetail = Loc.Format(Strings.BannerSearchable, DisplayFormat.Percent(SearchableFraction));
        SetUserPaused(IsUserPaused);
    }
}
