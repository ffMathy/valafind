using Valafind.App.ViewModels;
using Valafind.Core.Abstractions;
using Xunit;

namespace Valafind.App.Tests.ViewModels;

public sealed class IndexStatusViewModelTests
{
    private static readonly DateTimeOffset At = new(2026, 11, 16, 14, 32, 0, TimeSpan.Zero);

    [Fact]
    public void BusyStatusMatchesTheMockupTexts()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.PausedSystemBusy, IndexPhase.All, 6214, 6214, 182_930, 446_120, true,
            new PressureSample(At, 78, 70, 92d * 1024 * 1024, false), null), 30, 25);

        Assert.Equal("Indexing paused — system busy", vm.StateText);
        Assert.Equal("Paused — system busy", vm.ShortStateText);
        Assert.Equal(StatusTone.Busy, vm.Tone);
        Assert.True(vm.IsPaused);
        Assert.False(vm.IsActive);
        Assert.Equal("6,214 / 6,214", vm.FrequentText);
        Assert.True(vm.IsFrequentComplete);
        Assert.Equal("Frequent", vm.FrequentShortText);
        Assert.Equal("41%", vm.AllPercentText);
        Assert.Equal("41% · 182,930 of 446,120", vm.AllSummaryText);
        Assert.Equal("182,930 of 446,120 · paused", vm.AllCaptionText);
        Assert.Equal("78%", vm.CpuText);
        Assert.Equal(0.78, vm.CpuFraction, 3);
        Assert.True(vm.IsCpuHigh);
        Assert.Equal("92 MB/s", vm.DiskText);
        Assert.Equal(0.70, vm.DiskFraction, 3);
        Assert.True(vm.IsDiskHigh);
        Assert.True(vm.ShowBanner);
        Assert.Equal("Indexing paused while the system is busy", vm.BannerTitle);
        Assert.Equal("41% of your files are searchable", vm.BannerDetail);
        Assert.Equal("Index Now", vm.ResumeActionText);
        // Target markers: a little under the limits (27 % CPU, 22.5 % disk busy time).
        Assert.Equal(0.27, vm.CpuTargetFraction, 3);
        Assert.Equal("Target 27%", vm.CpuTargetText);
        Assert.Equal(0.225, vm.DiskTargetFraction, 3);
        Assert.Equal("Target 22%", vm.DiskTargetText);
        Assert.Equal("Pause indexing", vm.PauseMenuText);
        Assert.False(vm.HasGpu, "no GPU reading: the GPU meter is hidden");
        Assert.Equal("—", vm.GpuText);
        Assert.True(double.IsNaN(vm.GpuTargetFraction));
    }

    [Fact]
    public void GpuMeterShowsUtilisationAgainstTheGpuLimit()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.Running, IndexPhase.All, 6214, 6214, 182_930, 446_120, true,
            new PressureSample(At, 14, 10, null, false, GpuPercent: 42.4), null), 30, 25, 30);

        Assert.True(vm.HasGpu);
        Assert.Equal("42%", vm.GpuText);
        Assert.Equal(0.424, vm.GpuFraction, 3);
        Assert.True(vm.IsGpuHigh);
        Assert.Equal(0.27, vm.GpuTargetFraction, 3);
        Assert.Equal("Target 27%", vm.GpuTargetText);

        vm.Update(vm.Raw with { LastSample = new PressureSample(At, 14, 10, null, false, GpuPercent: 5) }, 30, 25, 30);
        Assert.False(vm.IsGpuHigh);
        Assert.Equal("5%", vm.GpuText);
    }

    [Fact]
    public void RunningStatusIsCompactForTheMacFooter()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.Running, IndexPhase.All, 6214, 6214, 182_930, 446_120, false,
            new PressureSample(At, 14, null, 4d * 1024 * 1024, false), "/x"), 30, 25);

        Assert.Equal("Indexing in the background", vm.StateText);
        Assert.Equal(StatusTone.Good, vm.Tone);
        Assert.False(vm.ShowBanner);
        Assert.Equal("Indexing in the background 41%", vm.CompactText);
        Assert.Equal("182,930 of 446,120+", vm.AllCountText);
        Assert.False(vm.IsCpuHigh);
        Assert.False(vm.IsDiskHigh);
        Assert.Equal("4 MB/s", vm.DiskText);
        Assert.True(vm.DiskFraction is > 0 and < 0.1);
        Assert.Equal(0.27, vm.CpuTargetFraction, 3);
        Assert.True(double.IsNaN(vm.DiskTargetFraction), "no busy-time reading: the disk meter shows throughput, no target");
        Assert.Equal(string.Empty, vm.DiskTargetText);
    }

    [Fact]
    public void OnBatteryExplainsWhenItResumes()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(IndexStatus.Initial with { State = IndexingState.PausedOnBattery }, 30, 25);
        Assert.True(double.IsNaN(vm.CpuTargetFraction), "no reading yet: no meters, no markers");
    }

    [Fact]
    public void UserPauseOffersResume()
    {
        // The user-pause flag is the persisted setting pushed by the host (single source of truth for tray + launcher).
        var vm = new IndexStatusViewModel();
        vm.SetUserPaused(true);
        vm.Update(IndexStatus.Initial with { State = IndexingState.PausedByUser }, 30, 25);
        Assert.True(vm.IsUserPaused);
        Assert.Equal("Resume", vm.ResumeActionText);
        Assert.Equal("Resume indexing", vm.PauseMenuText);
        Assert.Equal(StatusTone.Paused, vm.Tone);
    }

    [Fact]
    public void IncompletePhaseOneShowsPercent()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(IndexStatus.Initial with { State = IndexingState.Running, FrequentDone = 52, FrequentTotal = 100 }, 30, 25);
        Assert.False(vm.IsFrequentComplete);
        Assert.Equal("Frequent 52%", vm.FrequentShortText);
        Assert.Equal("—", vm.CpuText);
        Assert.False(vm.HasPressure);
    }

    [Fact]
    public void UpToDateIsFull()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.UpToDate, IndexPhase.Incremental, 10, 10, 90, 90, true, null, null), 30, 25);
        Assert.Equal(1, vm.AllFraction);
        Assert.Equal(1, vm.SearchableFraction);
        Assert.Equal("Up to date", vm.StateText);
        Assert.Equal("Index up to date", vm.CompactText);
        Assert.True(vm.IsUpToDate);
    }

    [Fact]
    public void CountsIndexedFilesPerTypeGroup()
    {
        var vm = new IndexStatusViewModel();
        Assert.False(vm.HasKindCounts);
        var counts = new Dictionary<FileKind, long>
        {
            [FileKind.Document] = 1000, [FileKind.Text] = 204, [FileKind.Pdf] = 312, [FileKind.Code] = 40, [FileKind.Notebook] = 2,
        };
        vm.Update(DesignData.IdleStatus with { IndexedByKind = counts }, 30, 25);

        Assert.True(vm.HasKindCounts);
        var documents = vm.KindCounts.Single(k => k.Label == "Documents");
        Assert.Equal(1204, documents.Count);
        Assert.Equal("1,204", documents.CountText);
        Assert.Equal(42, vm.KindCounts.Single(k => k.Label == "Code").Count);
        Assert.False(vm.KindCounts.Single(k => k.Label == "Mail").HasFiles);
        Assert.Equal("Documents 1,204 · PDFs 312 · Code 42", vm.KindCountsText);

        // The same item objects are updated in place, so the panel follows every status change.
        var pdfs = vm.KindCounts.Single(k => k.Label == "PDFs");
        vm.Update(DesignData.IdleStatus with { IndexedByKind = new Dictionary<FileKind, long> { [FileKind.Pdf] = 313 } }, 30, 25);
        Assert.Same(pdfs, vm.KindCounts.Single(k => k.Label == "PDFs"));
        Assert.Equal(313, pdfs.Count);
        Assert.Equal(0, documents.Count);
    }

    [Fact]
    public void ModelUnavailableIsAnError()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(IndexStatus.Initial with { State = IndexingState.ModelUnavailable }, 30, 25);
        Assert.Equal(StatusTone.Error, vm.Tone);
        Assert.True(vm.IsToneError);
        Assert.False(vm.IsActive);
    }

    private static StageProgress[] Stages(params (long Done, long Total, long CloudDone, long CloudTotal)[] stages) =>
        stages.Select(s => new StageProgress(s.Done, s.Total, s.CloudDone, s.CloudTotal)).ToArray();

    [Fact]
    public void PhaseTwoShowsItsStagesAndTheCloudFiles()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.Running, IndexPhase.All, 4, 4, 29, 39, true, null, null)
        {
            AllStages = Stages((26, 26, 0, 0), (3, 10, 1, 4), (0, 2, 0, 0), (0, 1, 0, 0)),
            Stage = 1,
            CloudOnDevice = 2,
        }, 30, 25);

        Assert.False(vm.IsPhase1Open);
        Assert.True(vm.IsPhase2Open);
        Assert.Equal("4 of 4 · done", vm.FrequentCaptionText);
        Assert.Equal("Everything else, in the same order.", vm.PhaseIntroText);
        Assert.Equal(["Documents", "Pictures", "Audio", "Video"], vm.Stages.Select(s => s.Name));
        Assert.Equal(["Stage 1 of 4", "Stage 2 of 4", "Stage 3 of 4", "Stage 4 of 4"], vm.Stages.Select(s => s.StepText));
        Assert.Equal([StageStatus.Done, StageStatus.Now, StageStatus.Next, StageStatus.Queued], vm.Stages.Select(s => s.Status));
        Assert.Equal(["Done", "Indexing now", "Up next", "Queued"], vm.Stages.Select(s => s.StatusText));
        Assert.Equal(["26 of 26", "3 of 10", "0 of 2", "0 of 1"], vm.Stages.Select(s => s.CountsText));
        Assert.Equal(["100%", "30%", "0%", "0%"], vm.Stages.Select(s => s.PercentText));
        Assert.Equal(("", " of 10"), (vm.Stages[1].CountBeforeText, vm.Stages[1].CountAfterText));
        Assert.Equal(["", "1 of 4 from the cloud", "", ""], vm.Stages.Select(s => s.CloudText));
        Assert.True(vm.HasCloud);
        Assert.Equal("1 of 4 cloud files indexed", vm.CloudCountText);
        Assert.Equal(("", "1", " of 4 cloud files indexed"), (vm.CloudBeforeText, vm.CloudDoneText, vm.CloudAfterText));
        Assert.Equal(0.25, vm.CloudFraction, 3);
        Assert.Equal("2 on this device for now", vm.CloudOnDeviceText);
    }

    [Fact]
    public void AQuietReWalkSaysItIsCheckingForChanges()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.Running, IndexPhase.Incremental, 395, 395, 83333, 83333, true, null, null)
        {
            AllStages = Stages((21637, 21637, 900, 900), (27339, 27339, 0, 0), (120, 120, 0, 0), (590, 590, 0, 0)),
            RecheckWalked = 1204,
        }, 30, 25);

        Assert.Equal("83,333 of 83,333 · checking for changes", vm.AllCaptionText);
        Assert.Equal("Checking for changes since last time · 1,204 of 83,333 files looked at", vm.PhaseIntroText);
        Assert.True(vm.HasCloud);
        Assert.Equal("900 of 900 cloud files indexed", vm.CloudCountText);
    }

    [Fact]
    public void ChangedFilesAfterPhaseTwoAreUpdatingNotQueued()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.Running, IndexPhase.Incremental, 0, 0, 0, 0, true, null, null), 30, 25);
        Assert.Equal("0 of 0 · updating changed files", vm.AllCaptionText);
        Assert.Equal("Everything else, in the same order.", vm.PhaseIntroText);

        vm.Update(new IndexStatus(IndexingState.Starting, IndexPhase.Frequent, 0, 0, 0, 0, false, null, null), 30, 25);
        Assert.Equal("0 of 0+ · queued", vm.AllCaptionText);
    }

    [Fact]
    public void PhaseOneIsOpenUntilItIsDone()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.Running, IndexPhase.Frequent, 1, 6, 0, 0, false, null, null)
        {
            FrequentStages = Stages((1, 4, 0, 0), (0, 2, 0, 0), (0, 0, 0, 0), (0, 0, 0, 0)),
            Stage = 0,
        }, 30, 25);

        Assert.True(vm.IsPhase1Open);
        Assert.True(vm.IsPhase2Later);
        Assert.Equal("1 of 6 · 16%", vm.FrequentCaptionText);
        Assert.Equal("The files you use most, kind by kind.", vm.PhaseIntroText);
        Assert.Equal([StageStatus.Now, StageStatus.Next, StageStatus.Queued, StageStatus.Queued], vm.Stages.Select(s => s.Status));
        Assert.False(vm.HasCloud);
        Assert.Equal(string.Empty, vm.CloudOnDeviceText);
    }

    [Fact]
    public void ThePausedStageSaysPausedAndTheWalkStillCounts()
    {
        var vm = new IndexStatusViewModel();
        vm.Update(new IndexStatus(IndexingState.PausedByUser, IndexPhase.All, 0, 0, 5, 9, false, null, null)
        {
            AllStages = Stages((5, 9, 0, 0), (0, 0, 0, 0), (0, 0, 0, 0), (0, 0, 0, 0)),
            Stage = 0,
        }, 30, 25);

        Assert.Equal(StageStatus.Paused, vm.Stages[0].Status);
        Assert.Equal("Paused", vm.Stages[0].StatusText);
        Assert.Equal("5 of 9+", vm.Stages[0].CountsText);
    }
}
