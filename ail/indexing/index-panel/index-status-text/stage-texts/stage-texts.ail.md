# Stage texts

How the indexer's status becomes the four stage cards and the cloud strip of the open phase.

```ail
node StageTexts : fn   level: 3-system
  why   Each stage must say the same about the same status wherever it is shown,
        in every language, and only one stage may be the one under way.   <- IndexStatusText
  what
    type StageStatus = "done" | "now" | "paused" | "next" | "queued"
    type StageTexts = { name: text, step: text, status: StageStatus, statusText: text, counts: text, percent: text, fraction: number, cloud: text? }
    stageTexts(status: IndexStatus) -> list of StageTexts — the open phase's four stages
    cloudTexts(status: IndexStatus) -> { count: text, fraction: number, onDevice: text? }? — nothing when the open phase has no file in a cloud folder
    The stage the open phase is on is the one the running pass reports (stage), when that pass is the open phase;
      else the first stage with fewer done than found; with none, every stage is "done" once the phase is complete
      (Phase 2: up to date, or its walk has counted everything and all is done) and "queued" while it is not (Phase 1
      before it has found anything). The stages before it are
      "done"; it is "now" while running, "paused" in the three paused states and "queued" while starting or without a
      model; the stage after it is "next" and the rest "queued". A stage's counts are "done of total", with a "+"
      after the total while Phase 2's walk is still counting; its percentage is rounded down (100% for a done stage
      with no files); its cloud text shows only when its cloudTotal is above 0.
    examples
      stageTexts({ state: "running", phase: "all", frequentDone: 4, frequentTotal: 4, allStages: [{ done: 26, total: 26, cloudDone: 0, cloudTotal: 0 }, { done: 3, total: 10, cloudDone: 1, cloudTotal: 4 }, { done: 0, total: 2, cloudDone: 0, cloudTotal: 0 }, { done: 0, total: 1, cloudDone: 0, cloudTotal: 0 }], stage: 1, discoveryComplete: true, … }) => [{ name: "Documents", step: "Stage 1 of 4", status: "done", statusText: "Done", counts: "26 of 26", percent: "100%", fraction: 1, cloud: nothing }, { name: "Pictures", step: "Stage 2 of 4", status: "now", statusText: "Indexing now", counts: "3 of 10", percent: "30%", fraction: 0.3, cloud: "1 of 4 from the cloud" }, { name: "Audio", step: "Stage 3 of 4", status: "next", statusText: "Up next", counts: "0 of 2", percent: "0%", fraction: 0, cloud: nothing }, { name: "Video", step: "Stage 4 of 4", status: "queued", statusText: "Queued", counts: "0 of 1", percent: "0%", fraction: 0, cloud: nothing }]
      stageTexts({ state: "pausedByUser", phase: "all", frequentDone: 0, frequentTotal: 0, allStages: [{ done: 5, total: 9, … }, …], stage: 0, discoveryComplete: false, … })[0] => { status: "paused", statusText: "Paused", counts: "5 of 9+", … }
      stageTexts({ state: "pausedByUser", phase: "frequent", frequentDone: 0, frequentTotal: 0, frequentStages: [{ done: 0, total: 0, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }], stage: nothing, … })[0].status => "queued"
      stageTexts({ state: "running", phase: "frequent", frequentDone: 1, frequentTotal: 6, frequentStages: [{ done: 1, total: 4, … }, { done: 0, total: 2, … }, { done: 0, total: 0, … }, { done: 0, total: 0, … }], stage: 0, … })[1].status => "next"
      cloudTexts({ phase: "all", allStages: [{ cloudDone: 2, cloudTotal: 5, … }, { cloudDone: 1, cloudTotal: 7, … }, { cloudDone: 0, cloudTotal: 0, … }, { cloudDone: 0, cloudTotal: 0, … }], cloudOnDevice: 4, … }) => { count: "3 of 12 cloud files indexed", fraction: 0.25, onDevice: "4 on this device for now" }
      cloudTexts({ phase: "all", allStages: [{ cloudTotal: 0, … }, …], … }) => nothing
  uses      IndexStatusText
  sources
    src/Valafind.App/ViewModels/IndexStatusViewModel.cs (stages and cloud strip)
    Redesign of the index panel, 2026-11-29 (four stages, cloud strip)
```
