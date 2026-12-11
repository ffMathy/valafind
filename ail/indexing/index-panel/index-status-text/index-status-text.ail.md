# Index status texts

How the indexer's status becomes the panel's texts, fractions and meters.

```ail
node IndexStatusText : fn   level: 3-system
  why   The panel, the Linux banner, the tray tooltip and the Mac footer must all say the same thing about the same
        status, in every language.   <- IndexPanel
  what
    type IndexState = "starting" | "running" | "pausedSystemBusy" | "pausedOnBattery" | "pausedByUser" | "upToDate" | "modelUnavailable"
    type IndexStatus = { state: IndexState, phase: Phase, frequentDone: integer, frequentTotal: integer, allDone: integer, allTotal: integer, discoveryComplete: boolean, sample: PressureSample?, indexedByKind: map of FileKind to integer, frequentStages: list of StageProgress, allStages: list of StageProgress, stage: integer?, cloudOnDevice: integer, recheckWalked: integer? } — recheckWalked counts the files a quiet re-walk has looked at, nothing when none runs
    type StageProgress = { done: integer, total: integer, cloudDone: integer, cloudTotal: integer } — one per kind, in IndexOrder's order (documents, pictures, audio, video); cloudTotal counts the files in cloud folders the pass found (and any other online-only file it handed to the cloud), cloudDone those of them that are done
    type StageStatus = "done" | "now" | "paused" | "next" | "queued"
    type StageTexts = { name: text, step: text, status: StageStatus, statusText: text, counts: text, percent: text, fraction: number, cloud: text? }
    type PressureSample = { cpuPercent: number, diskBusyPercent: number?, diskBytesPerSecond: number?, gpuPercent: number? }
    type StatusTexts = { shortState: text, frequentFiles: text, frequentShort: text, allPercent: text, allCaption: text, banner: text, cpuText: text, cpuHigh: boolean, cpuTarget: text, diskText: text, diskTarget: text?, upToDateTooltip: text }
    statusTexts(status: IndexStatus, maxCpu: number, maxDisk: number, maxGpu: number = 100) -> StatusTexts
    openPhase(status: IndexStatus) -> "frequent" | "all" — "frequent" while Phase 1 is not complete, else "all"
    stageTexts(status: IndexStatus) -> list of StageTexts — the open phase's four stages
    cloudTexts(status: IndexStatus) -> { count: text, fraction: number, onDevice: text? }? — nothing when the open phase has no file in a cloud folder
    phaseIntro(status: IndexStatus) -> text — the line above the open phase's stages
    percent(fraction: number) -> text — whole percent, rounded toward zero
    throughput(bytesPerSecond: number) -> text — MB/s with one decimal under 10, whole from 10
    Done never reads above total, for a phase, a stage or its cloud files: the indexer reports at most the total.
    The panel shows unless the state is "upToDate"; the paused banner shows for the three paused states.
    allFraction is allDone ÷ allTotal (0 without a total), and 1 when up to date; searchable is (frequentDone + allDone)
      ÷ (frequentTotal + allTotal), and 1 when up to date.
    Phase 1 counts as complete when frequentDone reaches frequentTotal, or, with no total, once the phase is past Phase 1.
    The stage the open phase is on is the one the running pass reports (stage), when that pass is the open phase;
      else the first stage with fewer done than found; with none, every stage is "done" once the phase is complete
      (Phase 2: up to date, or its walk has counted everything and all is done) and "queued" while it is not (Phase 1
      before it has found anything). The stages before it are
      "done"; it is "now" while running, "paused" in the three paused states and "queued" while starting or without a
      model; the stage after it is "next" and the rest "queued". A stage's counts are "done of total", with a "+"
      after the total while Phase 2's walk is still counting; its percentage is rounded down (100% for a done stage
      with no files); its cloud text shows only when its cloudTotal is above 0.
    Phase 2's caption word is "indexing" while running in Phase 2, or after it while new files are indexed (allDone
      below allTotal); "checking for changes" while running after it with a quiet re-walk under way (recheckWalked);
      "updating changed files" while otherwise running after it; "queued" while starting, or running before Phase 2;
      "paused", "stopped" (no model) or "done".
    The line above the stages is Phase 1's intro for Phase 1; for Phase 2 it is the re-walk's line while one runs, in
      any state, and Phase 2's intro otherwise.
    The CPU text is the whole computer's use, rounded; the disk text is the throughput when known, else the busy
      percent; the disk meter fills by busy time when known, else by throughput against 150 MB/s, and its tick shows
      only with busy time. A meter is "high" over its limit.
    examples
      percent(0.963) => "96%"
      percent(0.225) => "22%"
      percent(1.2) => "100%"
      throughput(734003) => "0.7 MB/s"
      throughput(15728640) => "15 MB/s"
      throughput(0) => "0 MB/s"
      statusTexts({ state: "running", phase: "all", frequentDone: 0, frequentTotal: 0, allDone: 26, allTotal: 27, discoveryComplete: true, … }, 30, 25).allCaption => "26 of 27 · indexing"
      statusTexts({ state: "running", phase: "all", allDone: 0, allTotal: 0, discoveryComplete: false, … }, 30, 25).allCaption => "0 of 0+ · indexing"
      statusTexts({ state: "running", phase: "incremental", allDone: 0, allTotal: 0, discoveryComplete: true, … }, 30, 25).allCaption => "0 of 0 · updating changed files"
      statusTexts({ state: "starting", phase: "frequent", allDone: 0, allTotal: 0, discoveryComplete: false, … }, 30, 25).allCaption => "0 of 0+ · queued"
      statusTexts({ state: "running", phase: "incremental", frequentDone: 395, frequentTotal: 395, allDone: 83333, allTotal: 83333, discoveryComplete: true, recheckWalked: 1204, … }, 30, 25).allCaption => "83,333 of 83,333 · checking for changes"
      phaseIntro({ state: "running", phase: "incremental", frequentDone: 395, frequentTotal: 395, allDone: 83333, allTotal: 83333, recheckWalked: 1204, … }) => "Checking for changes since last time · 1,204 of 83,333 files looked at"
      phaseIntro({ state: "running", phase: "all", frequentDone: 4, frequentTotal: 4, allDone: 3, allTotal: 9, recheckWalked: nothing, … }) => "Everything else, in the same order."
      statusTexts({ state: "pausedByUser", allDone: 26, allTotal: 27, … }, 30, 25).shortState => "Paused by you"
      statusTexts({ state: "pausedByUser", allDone: 26, allTotal: 27, … }, 30, 25).banner => "Indexing paused — 96% of your files are searchable"
      statusTexts({ state: "running", frequentDone: 0, frequentTotal: 0, phase: "all", … }, 30, 25).frequentFiles => "0 / 0 files"
      statusTexts({ state: "running", frequentDone: 52, frequentTotal: 100, phase: "frequent", … }, 30, 25).frequentShort => "Frequent 52%"
      statusTexts({ state: "running", sample: { cpuPercent: 38.4, diskBusyPercent: 3, diskBytesPerSecond: 734003 }, … }, 50, 25).cpuTarget => "Target 45%"
      statusTexts({ state: "running", sample: { cpuPercent: 38.4, diskBusyPercent: 3, diskBytesPerSecond: 734003 }, … }, 30, 25).cpuHigh => true
      statusTexts({ state: "running", sample: { cpuPercent: 38.4, diskBusyPercent: 3, diskBytesPerSecond: 734003 }, … }, 30, 25).diskText => "0.7 MB/s"
      statusTexts({ state: "running", sample: { cpuPercent: 10, diskBusyPercent: nothing, diskBytesPerSecond: 1000 }, … }, 30, 25).diskTarget => nothing
      statusTexts({ state: "upToDate", allDone: 412, … }, 30, 25).upToDateTooltip => "Index up to date · 412 files searchable"
      statusTexts({ state: "running", sample: nothing, … }, 30, 25).cpuText => "—"
      openPhase({ phase: "frequent", frequentDone: 3, frequentTotal: 10, … }) => "frequent"
      openPhase({ phase: "all", frequentDone: 10, frequentTotal: 10, … }) => "all"
      stageTexts({ state: "running", phase: "all", frequentDone: 4, frequentTotal: 4, allStages: [{ done: 26, total: 26, cloudDone: 0, cloudTotal: 0 }, { done: 3, total: 10, cloudDone: 1, cloudTotal: 4 }, { done: 0, total: 2, cloudDone: 0, cloudTotal: 0 }, { done: 0, total: 1, cloudDone: 0, cloudTotal: 0 }], stage: 1, discoveryComplete: true, … }) => [{ name: "Documents", step: "Stage 1 of 4", status: "done", statusText: "Done", counts: "26 of 26", percent: "100%", fraction: 1, cloud: nothing }, { name: "Pictures", step: "Stage 2 of 4", status: "now", statusText: "Indexing now", counts: "3 of 10", percent: "30%", fraction: 0.3, cloud: "1 of 4 from the cloud" }, { name: "Audio", step: "Stage 3 of 4", status: "next", statusText: "Up next", counts: "0 of 2", percent: "0%", fraction: 0, cloud: nothing }, { name: "Video", step: "Stage 4 of 4", status: "queued", statusText: "Queued", counts: "0 of 1", percent: "0%", fraction: 0, cloud: nothing }]
      stageTexts({ state: "pausedByUser", phase: "all", frequentDone: 0, frequentTotal: 0, allStages: [{ done: 5, total: 9, … }, …], stage: 0, discoveryComplete: false, … })[0] => { status: "paused", statusText: "Paused", counts: "5 of 9+", … }
      statusTexts({ state: "running", phase: "incremental", allDone: 1, allTotal: 2, discoveryComplete: true, … }, 30, 25).allCaption => "1 of 2 · indexing"
      stageTexts({ state: "pausedByUser", phase: "frequent", frequentDone: 0, frequentTotal: 0, frequentStages: [{ done: 0, total: 0, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }], stage: nothing, … })[0].status => "queued"
      stageTexts({ state: "running", phase: "frequent", frequentDone: 1, frequentTotal: 6, frequentStages: [{ done: 1, total: 4, … }, { done: 0, total: 2, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }], stage: 0, … })[1].status => "next"
      cloudTexts({ phase: "all", allStages: [{ cloudDone: 2, cloudTotal: 5, … }, { cloudDone: 1, cloudTotal: 7, … }, { cloudDone: 0, cloudTotal: 0, … }, { cloudDone: 0, cloudTotal: 0, … }], cloudOnDevice: 4, … }) => { count: "3 of 12 cloud files indexed", fraction: 0.25, onDevice: "4 on this device for now" }
      cloudTexts({ phase: "all", allStages: [{ cloudTotal: 0, … }, …], … }) => nothing
  how
    decide percentages round toward zero
      because a stage or phase must never read 100% while files are still left; rounding toward zero shows 100% only
        when everything is done (DisplayFormat.Percent (MidpointRounding.ToZero); commit 3909ab0;
        IndexStatusViewModelTests; inferred, approved by the owner 2026-12-11)
    decide the "user paused" captions follow the saved setting, not the indexer
      because the tray and launcher toggles must agree with their captions while the indexer is starting or has no model (code comment)
  sources
    src/Valafind.App/ViewModels/IndexStatusViewModel.cs, src/Valafind.App/ViewModels/DisplayFormat.cs
    src/Valafind.Core/Abstractions/Contracts.cs (IndexingState, IndexPhase)
    GitHub PR #12 (counts per type), PR #16 (target ticks, disk tick only with busy time)
    Redesign of the index panel, 2026-11-29 (phases as tabs, four stages, cloud strip)
```
