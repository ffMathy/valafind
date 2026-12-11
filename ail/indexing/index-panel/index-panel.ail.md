# The index panel

The launcher's view of indexing: the two phases as tabs, the four stages of the phase under way with how many files
of each are done, how many of the files in cloud folders are indexed, and the state with the processor and disk meters. It
shows only while indexing is under way, paused or waiting for the model.

```ail
node IndexPanel : view   level: 2-experience
  why   Indexing runs for hours or days on a big home folder; the user needs to see that it progresses, which phase and
        which kind of file it is on, what comes next, and that it keeps to their limits and leaves no cloud files on
        the disk, without it cluttering the launcher once it is done.   <- Indexing
  what
    Scenario: the panel shows while new files are indexed
      Given Valafind was up to date and the user saved 300 new notes in the home folder
      When the user opens the launcher with nothing typed
      Then the "Index" panel shows the tabs "Phase 1 · Frequently used" and "Phase 2 · Home folder" with a percentage,
        the state "Indexing in the background" with the CPU and Disk meters
    Scenario: the panel gives way to "Up to date"
      Given the user saved a handful of new notes (such as 5), and the panel shows while they are indexed
      When the last of them is done (a minute or two; keep the search box empty, or indexing holds back)
      Then the panel is gone and the footer reads "Up to date"
    Scenario: pausing shows in the panel
      When the user chooses "Pause indexing" in the launcher's menu
      Then the state reads "Paused by you" and Phase 2's caption ends "· paused"
    After a restart the totals of the last finished walk are shown, per stage and for cloud files too; a quiet re-walk
      keeps them until it ends. A new file saved while no walk runs joins Phase 2's totals, its stage's and, in a cloud
      folder, the cloud count, and counts as done once indexed.
    Under the header, the phases are tabs (PhaseTabs) over a card with the open phase's stages (StageCards) and its
      cloud files (CloudStrip).
    Files saved one after another keep the panel: indexing counts as up to date only once no change has come in for a
      second.
    The CPU meter shows the whole computer's processor use with its percentage, the Disk meter the disk's busy time
      with the throughput ("0.7 MB/s"); each has a tick at its target, and a meter over its limit turns orange.
      A GPU meter appears where the system reports graphics card use. Before the first measurement the meters read "—".
  look
    Under the results, above the filter chips. A header row: the title "Index" in semibold 13 at the left; at the right
      the state in semibold 12.5 after an 8-wide dot, green while indexing, amber while paused, red without a model, then
      "CPU" and "Disk" (and "GPU") in grey 11.5, each a 56-wide, 4-tall blue bar (orange over the limit) with a dark tick
      at the target and its value after it.
  copy
    panel.title          "Index"
    count                "{0} of {1}"
    state.running        "Indexing in the background"
    state.starting       "Starting"
    state.pausedByUser   "Paused by you"
    state.onBattery      "Paused — on battery"
    state.noModel        "Model unavailable"
    meter.cpu            "CPU"
    meter.disk           "Disk"
    meter.gpu            "GPU"
    upToDate             "Up to date"
    upToDate.tooltip     "Index up to date · {0} files searchable"
  uses      IndexStatusText, PhaseTabs, StageCards, CloudStrip
  children  IndexStatusText, PhaseTabs, StageCards, CloudStrip
  how
    decide indexing is up to date only a second after the last change came in
      because files saved one after another arrive a moment apart; without the wait the panel vanished and came back
        between them
      rejected holding the panel in the view, because the tray and the footer would then disagree with it
  sources
    Redesign on the Design canvas, 2026-11-29: direction A (stages in a pipeline) refined as A1 (phases as tabs)
    GitHub PRs #4 (index progress on every launcher), #5 (panel only while indexing; quiet "up to date"), #12 (counts per type), #16 (target ticks), #27 (GPU meter)
    driven on Linux (Xvfb, openbox) 2026-11-25: 25 notes saved; panel "Phase 1 · Frequently used ✓ 0 / 0 files", "Phase 2 · Home folder 0%", "0 of 0 · queued", "Indexing in the background", "CPU 10%", "Disk 0 MB/s", "Documents 5" then "16"; after a change of folders "0 of 0+ · indexing", then "26 of 27 · indexing 96%"; paused "26 of 27 · paused"; done: "Up to date"
    src/Valafind.App/Views/Common/IndexPanelView.axaml, src/Valafind.App/Views/Linux/LinuxLauncherView.axaml (colours)
    src/Valafind.App/ViewModels/LauncherViewModel.cs (RefreshIndexScope), src/Valafind.App/Localization/Strings.resx
```
