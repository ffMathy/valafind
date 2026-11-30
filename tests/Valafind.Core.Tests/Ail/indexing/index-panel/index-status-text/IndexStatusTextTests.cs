// ail-derived-from: IndexStatusText@2a8067f58e2f407b
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Valafind.Core.Ail;
using Xunit;

namespace Valafind.Core.Tests.Ail;

public sealed class IndexStatusTextTests
{
    private sealed class CultureScope : IDisposable
    {
        private readonly CultureInfo _culture;
        private readonly CultureInfo _uiCulture;

        public CultureScope(string name)
        {
            _culture = CultureInfo.CurrentCulture;
            _uiCulture = CultureInfo.CurrentUICulture;
            CultureInfo.CurrentCulture = new CultureInfo(name);
            CultureInfo.CurrentUICulture = new CultureInfo(name);
        }

        public void Dispose()
        {
            CultureInfo.CurrentCulture = _culture;
            CultureInfo.CurrentUICulture = _uiCulture;
        }
    }

    private static CultureScope English() => new("en-US");

    private static StageProgress Stage(int done = 0, int total = 0, int cloudDone = 0, int cloudTotal = 0) =>
        new StageProgress { Done = done, Total = total, CloudDone = cloudDone, CloudTotal = cloudTotal };

    private static List<StageProgress> EmptyStages() =>
        new List<StageProgress> { Stage(), Stage(), Stage(), Stage() };

    // A fresh status with sensible values for every field the example leaves open ("…").
    private static IndexStatus Status() => new IndexStatus
    {
        State = IndexState.Running,
        Phase = IndexPhase.All,
        FrequentDone = 0,
        FrequentTotal = 0,
        AllDone = 0,
        AllTotal = 0,
        DiscoveryComplete = true,
        Sample = null,
        FrequentStages = EmptyStages(),
        AllStages = EmptyStages(),
        Stage = null,
        CloudOnDevice = 0,
        RecheckWalked = null,
    };

    private static void AssertWord(string expected, object? actual)
    {
        Assert.NotNull(actual);
        Assert.Equal(expected, actual!.ToString(), ignoreCase: true);
    }

    [Fact(DisplayName = "example 1: percent(0.963) => \"96%\"")]
    public void Example01()
    {
        using var _ = English();
        Assert.Equal("96%", IndexStatusText.Percent(0.963));
    }

    [Fact(DisplayName = "example 2: percent(0.225) => \"22%\"")]
    public void Example02()
    {
        using var _ = English();
        Assert.Equal("22%", IndexStatusText.Percent(0.225));
    }

    [Fact(DisplayName = "example 3: percent(1.2) => \"100%\"")]
    public void Example03()
    {
        using var _ = English();
        Assert.Equal("100%", IndexStatusText.Percent(1.2));
    }

    [Fact(DisplayName = "example 4: throughput(734003) => \"0.7 MB/s\"")]
    public void Example04()
    {
        using var _ = English();
        Assert.Equal("0.7 MB/s", IndexStatusText.Throughput(734003));
    }

    [Fact(DisplayName = "example 5: throughput(15728640) => \"15 MB/s\"")]
    public void Example05()
    {
        using var _ = English();
        Assert.Equal("15 MB/s", IndexStatusText.Throughput(15728640));
    }

    [Fact(DisplayName = "example 6: throughput(0) => \"0 MB/s\"")]
    public void Example06()
    {
        using var _ = English();
        Assert.Equal("0 MB/s", IndexStatusText.Throughput(0));
    }

    [Fact(DisplayName = "example 7: statusTexts({ state: \"running\", phase: \"all\", frequentDone: 0, frequentTotal: 0, allDone: 26, allTotal: 27, discoveryComplete: true, … }, 30, 25).allCaption => \"26 of 27 · indexing\"")]
    public void Example07()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.All,
            FrequentDone = 0,
            FrequentTotal = 0,
            AllDone = 26,
            AllTotal = 27,
            DiscoveryComplete = true,
        };
        Assert.Equal("26 of 27 · indexing", IndexStatusText.StatusTexts(status, 30, 25).AllCaption);
    }

    [Fact(DisplayName = "example 8: statusTexts({ state: \"running\", phase: \"all\", allDone: 0, allTotal: 0, discoveryComplete: false, … }, 30, 25).allCaption => \"0 of 0+ · indexing\"")]
    public void Example08()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.All,
            AllDone = 0,
            AllTotal = 0,
            DiscoveryComplete = false,
        };
        Assert.Equal("0 of 0+ · indexing", IndexStatusText.StatusTexts(status, 30, 25).AllCaption);
    }

    [Fact(DisplayName = "example 9: statusTexts({ state: \"running\", phase: \"incremental\", allDone: 0, allTotal: 0, discoveryComplete: true, … }, 30, 25).allCaption => \"0 of 0 · updating changed files\"")]
    public void Example09()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.Incremental,
            AllDone = 0,
            AllTotal = 0,
            DiscoveryComplete = true,
        };
        Assert.Equal("0 of 0 · updating changed files", IndexStatusText.StatusTexts(status, 30, 25).AllCaption);
    }

    [Fact(DisplayName = "example 10: statusTexts({ state: \"starting\", phase: \"frequent\", allDone: 0, allTotal: 0, discoveryComplete: false, … }, 30, 25).allCaption => \"0 of 0+ · queued\"")]
    public void Example10()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Starting,
            Phase = IndexPhase.Frequent,
            AllDone = 0,
            AllTotal = 0,
            DiscoveryComplete = false,
        };
        Assert.Equal("0 of 0+ · queued", IndexStatusText.StatusTexts(status, 30, 25).AllCaption);
    }

    [Fact(DisplayName = "example 11: statusTexts({ state: \"running\", phase: \"incremental\", frequentDone: 395, frequentTotal: 395, allDone: 83333, allTotal: 83333, discoveryComplete: true, recheckWalked: 1204, … }, 30, 25).allCaption => \"83,333 of 83,333 · checking for changes\"")]
    public void Example11()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.Incremental,
            FrequentDone = 395,
            FrequentTotal = 395,
            AllDone = 83333,
            AllTotal = 83333,
            DiscoveryComplete = true,
            RecheckWalked = 1204,
        };
        Assert.Equal("83,333 of 83,333 · checking for changes", IndexStatusText.StatusTexts(status, 30, 25).AllCaption);
    }

    [Fact(DisplayName = "example 12: phaseIntro({ state: \"running\", phase: \"incremental\", frequentDone: 395, frequentTotal: 395, allDone: 83333, allTotal: 83333, recheckWalked: 1204, … }) => \"Checking for changes since last time · 1,204 of 83,333 files looked at\"")]
    public void Example12()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.Incremental,
            FrequentDone = 395,
            FrequentTotal = 395,
            AllDone = 83333,
            AllTotal = 83333,
            RecheckWalked = 1204,
        };
        Assert.Equal("Checking for changes since last time · 1,204 of 83,333 files looked at", IndexStatusText.PhaseIntro(status));
    }

    [Fact(DisplayName = "example 13: phaseIntro({ state: \"running\", phase: \"all\", frequentDone: 4, frequentTotal: 4, allDone: 3, allTotal: 9, recheckWalked: nothing, … }) => \"Everything else, in the same order.\"")]
    public void Example13()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.All,
            FrequentDone = 4,
            FrequentTotal = 4,
            AllDone = 3,
            AllTotal = 9,
            RecheckWalked = null,
        };
        Assert.Equal("Everything else, in the same order.", IndexStatusText.PhaseIntro(status));
    }

    [Fact(DisplayName = "example 14: statusTexts({ state: \"pausedByUser\", allDone: 26, allTotal: 27, … }, 30, 25).shortState => \"Paused by you\"")]
    public void Example14()
    {
        using var _ = English();
        var status = Status() with { State = IndexState.PausedByUser, AllDone = 26, AllTotal = 27 };
        Assert.Equal("Paused by you", IndexStatusText.StatusTexts(status, 30, 25).ShortState);
    }

    [Fact(DisplayName = "example 15: statusTexts({ state: \"pausedByUser\", allDone: 26, allTotal: 27, … }, 30, 25).banner => \"Indexing paused — 96% of your files are searchable\"")]
    public void Example15()
    {
        using var _ = English();
        var status = Status() with { State = IndexState.PausedByUser, AllDone = 26, AllTotal = 27 };
        Assert.Equal("Indexing paused — 96% of your files are searchable", IndexStatusText.StatusTexts(status, 30, 25).Banner);
    }

    [Fact(DisplayName = "example 16: statusTexts({ state: \"running\", frequentDone: 0, frequentTotal: 0, phase: \"all\", … }, 30, 25).frequentFiles => \"0 / 0 files\"")]
    public void Example16()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            FrequentDone = 0,
            FrequentTotal = 0,
            Phase = IndexPhase.All,
        };
        Assert.Equal("0 / 0 files", IndexStatusText.StatusTexts(status, 30, 25).FrequentFiles);
    }

    [Fact(DisplayName = "example 17: statusTexts({ state: \"running\", frequentDone: 52, frequentTotal: 100, phase: \"frequent\", … }, 30, 25).frequentShort => \"Frequent 52%\"")]
    public void Example17()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            FrequentDone = 52,
            FrequentTotal = 100,
            Phase = IndexPhase.Frequent,
        };
        Assert.Equal("Frequent 52%", IndexStatusText.StatusTexts(status, 30, 25).FrequentShort);
    }

    [Fact(DisplayName = "example 18: statusTexts({ state: \"running\", sample: { cpuPercent: 38.4, diskBusyPercent: 3, diskBytesPerSecond: 734003 }, … }, 50, 25).cpuTarget => \"Target 45%\"")]
    public void Example18()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Sample = new PressureSample { CpuPercent = 38.4, DiskBusyPercent = 3, DiskBytesPerSecond = 734003 },
        };
        Assert.Equal("Target 45%", IndexStatusText.StatusTexts(status, 50, 25).CpuTarget);
    }

    [Fact(DisplayName = "example 19: statusTexts({ state: \"running\", sample: { cpuPercent: 38.4, diskBusyPercent: 3, diskBytesPerSecond: 734003 }, … }, 30, 25).cpuHigh => true")]
    public void Example19()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Sample = new PressureSample { CpuPercent = 38.4, DiskBusyPercent = 3, DiskBytesPerSecond = 734003 },
        };
        Assert.True(IndexStatusText.StatusTexts(status, 30, 25).CpuHigh);
    }

    [Fact(DisplayName = "example 20: statusTexts({ state: \"running\", sample: { cpuPercent: 38.4, diskBusyPercent: 3, diskBytesPerSecond: 734003 }, … }, 30, 25).diskText => \"0.7 MB/s\"")]
    public void Example20()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Sample = new PressureSample { CpuPercent = 38.4, DiskBusyPercent = 3, DiskBytesPerSecond = 734003 },
        };
        Assert.Equal("0.7 MB/s", IndexStatusText.StatusTexts(status, 30, 25).DiskText);
    }

    [Fact(DisplayName = "example 21: statusTexts({ state: \"running\", sample: { cpuPercent: 10, diskBusyPercent: nothing, diskBytesPerSecond: 1000 }, … }, 30, 25).diskTarget => nothing")]
    public void Example21()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Sample = new PressureSample { CpuPercent = 10, DiskBusyPercent = null, DiskBytesPerSecond = 1000 },
        };
        Assert.Null(IndexStatusText.StatusTexts(status, 30, 25).DiskTarget);
    }

    [Fact(DisplayName = "example 22: statusTexts({ state: \"upToDate\", allDone: 412, … }, 30, 25).upToDateTooltip => \"Index up to date · 412 files searchable\"")]
    public void Example22()
    {
        using var _ = English();
        var status = Status() with { State = IndexState.UpToDate, AllDone = 412 };
        Assert.Equal("Index up to date · 412 files searchable", IndexStatusText.StatusTexts(status, 30, 25).UpToDateTooltip);
    }

    [Fact(DisplayName = "example 23: statusTexts({ state: \"running\", sample: nothing, … }, 30, 25).cpuText => \"—\"")]
    public void Example23()
    {
        using var _ = English();
        var status = Status() with { State = IndexState.Running, Sample = null };
        Assert.Equal("—", IndexStatusText.StatusTexts(status, 30, 25).CpuText);
    }

    [Fact(DisplayName = "example 24: openPhase({ phase: \"frequent\", frequentDone: 3, frequentTotal: 10, … }) => \"frequent\"")]
    public void Example24()
    {
        using var _ = English();
        var status = Status() with { Phase = IndexPhase.Frequent, FrequentDone = 3, FrequentTotal = 10 };
        AssertWord("frequent", IndexStatusText.OpenPhase(status));
    }

    [Fact(DisplayName = "example 25: openPhase({ phase: \"all\", frequentDone: 10, frequentTotal: 10, … }) => \"all\"")]
    public void Example25()
    {
        using var _ = English();
        var status = Status() with { Phase = IndexPhase.All, FrequentDone = 10, FrequentTotal = 10 };
        AssertWord("all", IndexStatusText.OpenPhase(status));
    }

    [Fact(DisplayName = "example 26: stageTexts({ state: \"running\", phase: \"all\", frequentDone: 4, frequentTotal: 4, allStages: [{ done: 26, total: 26, cloudDone: 0, cloudTotal: 0 }, { done: 3, total: 10, cloudDone: 1, cloudTotal: 4 }, { done: 0, total: 2, cloudDone: 0, cloudTotal: 0 }, { done: 0, total: 1, cloudDone: 0, cloudTotal: 0 }], stage: 1, discoveryComplete: true, … }) => [Documents Done 26 of 26 100%, Pictures Indexing now 3 of 10 30% 1 of 4 from the cloud, Audio Up next 0 of 2 0%, Video Queued 0 of 1 0%]")]
    public void Example26()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.All,
            FrequentDone = 4,
            FrequentTotal = 4,
            AllStages = new List<StageProgress>
            {
                Stage(26, 26, 0, 0),
                Stage(3, 10, 1, 4),
                Stage(0, 2, 0, 0),
                Stage(0, 1, 0, 0),
            },
            Stage = 1,
            DiscoveryComplete = true,
        };

        var stages = IndexStatusText.StageTexts(status).ToList();
        Assert.Equal(4, stages.Count);

        Assert.Equal("Documents", stages[0].Name);
        Assert.Equal("Stage 1 of 4", stages[0].Step);
        AssertWord("done", stages[0].Status);
        Assert.Equal("Done", stages[0].StatusText);
        Assert.Equal("26 of 26", stages[0].Counts);
        Assert.Equal("100%", stages[0].Percent);
        Assert.Equal(1.0, stages[0].Fraction, 9);
        Assert.Null(stages[0].Cloud);

        Assert.Equal("Pictures", stages[1].Name);
        Assert.Equal("Stage 2 of 4", stages[1].Step);
        AssertWord("now", stages[1].Status);
        Assert.Equal("Indexing now", stages[1].StatusText);
        Assert.Equal("3 of 10", stages[1].Counts);
        Assert.Equal("30%", stages[1].Percent);
        Assert.Equal(0.3, stages[1].Fraction, 9);
        Assert.Equal("1 of 4 from the cloud", stages[1].Cloud);

        Assert.Equal("Audio", stages[2].Name);
        Assert.Equal("Stage 3 of 4", stages[2].Step);
        AssertWord("next", stages[2].Status);
        Assert.Equal("Up next", stages[2].StatusText);
        Assert.Equal("0 of 2", stages[2].Counts);
        Assert.Equal("0%", stages[2].Percent);
        Assert.Equal(0.0, stages[2].Fraction, 9);
        Assert.Null(stages[2].Cloud);

        Assert.Equal("Video", stages[3].Name);
        Assert.Equal("Stage 4 of 4", stages[3].Step);
        AssertWord("queued", stages[3].Status);
        Assert.Equal("Queued", stages[3].StatusText);
        Assert.Equal("0 of 1", stages[3].Counts);
        Assert.Equal("0%", stages[3].Percent);
        Assert.Equal(0.0, stages[3].Fraction, 9);
        Assert.Null(stages[3].Cloud);
    }

    [Fact(DisplayName = "example 27: stageTexts({ state: \"pausedByUser\", phase: \"all\", frequentDone: 0, frequentTotal: 0, allStages: [{ done: 5, total: 9, … }, …], stage: 0, discoveryComplete: false, … })[0] => { status: \"paused\", statusText: \"Paused\", counts: \"5 of 9+\", … }")]
    public void Example27()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.PausedByUser,
            Phase = IndexPhase.All,
            FrequentDone = 0,
            FrequentTotal = 0,
            AllStages = new List<StageProgress> { Stage(5, 9), Stage(), Stage(), Stage() },
            Stage = 0,
            DiscoveryComplete = false,
        };

        var first = IndexStatusText.StageTexts(status).ToList()[0];
        AssertWord("paused", first.Status);
        Assert.Equal("Paused", first.StatusText);
        Assert.Equal("5 of 9+", first.Counts);
    }

    [Fact(DisplayName = "example 28: statusTexts({ state: \"running\", phase: \"incremental\", allDone: 1, allTotal: 2, discoveryComplete: true, … }, 30, 25).allCaption => \"1 of 2 · indexing\"")]
    public void Example28()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.Incremental,
            AllDone = 1,
            AllTotal = 2,
            DiscoveryComplete = true,
        };
        Assert.Equal("1 of 2 · indexing", IndexStatusText.StatusTexts(status, 30, 25).AllCaption);
    }

    [Fact(DisplayName = "example 29: stageTexts({ state: \"pausedByUser\", phase: \"frequent\", frequentDone: 0, frequentTotal: 0, frequentStages: [{ done: 0, total: 0, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }], stage: nothing, … })[0].status => \"queued\"")]
    public void Example29()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.PausedByUser,
            Phase = IndexPhase.Frequent,
            FrequentDone = 0,
            FrequentTotal = 0,
            FrequentStages = new List<StageProgress> { Stage(0, 0), Stage(0, 0), Stage(0, 0), Stage(0, 0) },
            Stage = null,
        };
        AssertWord("queued", IndexStatusText.StageTexts(status).ToList()[0].Status);
    }

    [Fact(DisplayName = "example 30: stageTexts({ state: \"running\", phase: \"frequent\", frequentDone: 1, frequentTotal: 6, frequentStages: [{ done: 1, total: 4, … }, { done: 0, total: 2, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }], stage: 0, … })[1].status => \"next\"")]
    public void Example30()
    {
        using var _ = English();
        var status = Status() with
        {
            State = IndexState.Running,
            Phase = IndexPhase.Frequent,
            FrequentDone = 1,
            FrequentTotal = 6,
            FrequentStages = new List<StageProgress> { Stage(1, 4), Stage(0, 2), Stage(0, 0), Stage(0, 0) },
            Stage = 0,
        };
        AssertWord("next", IndexStatusText.StageTexts(status).ToList()[1].Status);
    }

    [Fact(DisplayName = "example 31: cloudTexts({ phase: \"all\", allStages: [{ cloudDone: 2, cloudTotal: 5, … }, { cloudDone: 1, cloudTotal: 7, … }, { cloudDone: 0, cloudTotal: 0, … }, { cloudDone: 0, cloudTotal: 0, … }], cloudOnDevice: 4, … }) => { count: \"3 of 12 cloud files indexed\", fraction: 0.25, onDevice: \"4 on this device for now\" }")]
    public void Example31()
    {
        using var _ = English();
        var status = Status() with
        {
            Phase = IndexPhase.All,
            AllStages = new List<StageProgress>
            {
                Stage(cloudDone: 2, cloudTotal: 5),
                Stage(cloudDone: 1, cloudTotal: 7),
                Stage(cloudDone: 0, cloudTotal: 0),
                Stage(cloudDone: 0, cloudTotal: 0),
            },
            CloudOnDevice = 4,
        };

        var cloud = IndexStatusText.CloudTexts(status);
        Assert.NotNull(cloud);
        Assert.Equal("3 of 12 cloud files indexed", cloud!.Count);
        Assert.Equal(0.25, cloud.Fraction, 9);
        Assert.Equal("4 on this device for now", cloud.OnDevice);
    }

    [Fact(DisplayName = "example 32: cloudTexts({ phase: \"all\", allStages: [{ cloudTotal: 0, … }, …], … }) => nothing")]
    public void Example32()
    {
        using var _ = English();
        var status = Status() with
        {
            Phase = IndexPhase.All,
            AllStages = new List<StageProgress>
            {
                Stage(cloudTotal: 0),
                Stage(cloudTotal: 0),
                Stage(cloudTotal: 0),
                Stage(cloudTotal: 0),
            },
        };
        Assert.Null(IndexStatusText.CloudTexts(status));
    }
}
