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
      Given Valafind was up to date and the user saved 25 new notes in the home folder
      When the user opens the launcher with nothing typed
      Then the "Index" panel shows the tabs "Phase 1 · Frequently used" and "Phase 2 · Home folder" with a percentage,
        the state "Indexing in the background" with the CPU and Disk meters
      And under the tab of the phase under way, the stages "Documents", "Pictures", "Audio" and "Video", each "Stage 1
        of 4" to "Stage 4 of 4", with how many of its files are done, such as "16 of 26", growing as files are done
    Scenario: the panel gives way to "Up to date"
      Given the panel shows while files are indexed
      When the last file is done
      Then the panel is gone and the footer reads "Up to date"
    Scenario: pausing shows in the panel
      When the user chooses "Pause indexing" in the launcher's menu
      Then the state reads "Paused by you" and Phase 2's caption ends "· paused"
    The two phases are tabs, side by side. The tab of the phase under way is open: it is joined to the card under it,
      which shows that phase's four stages. Phase 1 is under way until it is done, then Phase 2; once Phase 1 is done
      its tab shows a check, and Phase 2's tab a "Now" badge while Phase 2 runs.
    Phase 1's caption is "done of total · word"; it has its percentage while it runs and "done" once complete, for
      example "0 of 0 · done" when no file was used recently.
    Phase 2 is named after what is indexed: "Home folder" (no folder listed, or only the home
      folder), the folder's name when one other folder is listed, or "3 folders";
      a tooltip names them ("Everything in your home folder (~)"). Its caption is "done of total · word", with a "+"
      after the total while the walk is still counting, and the word "indexing", "checking for changes", "updating changed
      files", "queued" (waiting for its turn or starting), "paused", "stopped" (no model) or "done"; its percentage is at the tab's right. Percentages are
      rounded down.
    Above the stages, one line says what the open phase does: Phase 1 "The files you use most, kind by kind." and
      Phase 2 "Everything else, in the same order."
    The stages are documents, pictures, audio and video, in that order, joined by arrows. Each shows "Stage n of 4", its
      name, a status, "done of total" with its percentage, and a bar. The status is "Done" once every file of the
      stage is, "Indexing now" for the stage the phase is on, "Paused" for that stage while indexing is paused, "Up
      next" for the one after it and "Queued" for the rest; in a phase that has not started, every stage is "Queued".
      A stage with files in cloud folders (OneDrive, Dropbox and the like) says how many of them are done: "3 of 12
      from the cloud".
    The Documents stage's tooltip counts the indexed files by type, in the filter chips' groups, without overlap:
      Documents (with plain text), PDFs, Spreadsheets, Slides, Mail, Code (with notebooks), Images, Media (audio and
      video) and Other (with archives); empty groups are left out.
    When the open phase has files in cloud folders, a strip under the stages says "3 of 12 cloud files indexed" with a
      bar, explains "Online-only files are downloaded once, read, then made online-only again.", and, while any are on
      the disk, "5 on this device for now". Without files in cloud folders the strip is hidden.
    After a restart the totals of the last finished walk are shown, per stage and for cloud files too; a quiet re-walk
      keeps them until it ends. A new file saved while no walk runs joins Phase 2's totals, its stage's and, in a cloud
      folder, the cloud count, and counts as done once indexed.
    While a quiet re-walk runs (the check for changes made while Valafind was not running, or the daily re-walk), Phase
      2's caption word is "checking for changes" and the line above its stages reads "Checking for changes since last
      time · 1,204 of 83,333 files looked at", the second number being the last walk's total.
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
    Under it the two tabs in a row 6 apart, Phase 1's two fifths of the width and Phase 2's the rest: each has corners of 10 at
      the top only, a hairline border, 10 by 14 padding, a 22-wide circle (green with a white check once done, blue with
      a white "1" or "2" while under way, white with a grey ring and grey number before), the name in semibold 12.5 and
      the caption in grey 11.5 under it. A closed tab is light grey; the open tab is white, has a 3-tall blue line along
      its top, has no border at its bottom, so it opens into the card, and Phase 2's open tab shows a blue "Now"
      pill and its percentage at its right.
    The card: white, hairline border, corners of 12 at the bottom; its top edge is the tabs' bottom edges. Inside, 16 apart from the
      edges: the phase's line in 12.5, then the four stage cards in a row, 6 apart, with a grey chevron between each.
    A stage card: the four share the width equally; corners of 10, 12 by 14 padding, hairline border, white; the stage
      the phase is on has a 2-wide blue border and a pale blue fill. From the top: "Stage n of 4" in grey semibold 11;
      the name in semibold 13.5; the status pill at the left (semibold 11, pale green with dark green text for "Done",
      blue with white text for "Indexing now", amber for "Paused", light grey with grey text otherwise); the done
      count in semibold 20, "of total" in grey 12.5 and the percentage in semibold 12.5 at the right; a 6-tall bar,
      green once done, blue otherwise; the cloud line in grey 12 after a teal cloud icon. Stages not yet started have
      grey names and numbers.
    The cloud strip runs along the bottom of the card behind a pale teal hairline, on a pale teal fill: a teal cloud
      icon, the count with the indexed number in bold, a 100-wide 6-tall teal bar, the explanation in grey, and at the
      right the "on this device" pill, white with a pale teal border, in semibold teal text.
  copy
    panel.title          "Index"
    phase1               "Phase 1 · Frequently used"
    phase2               "Phase 2 · {0}"
    phase1.intro         "The files you use most, kind by kind."
    phase2.intro         "Everything else, in the same order."
    scope.home           "Home folder"
    scope.folders        "{0} folders"
    scope.tooltip.home   "Everything in your home folder ({0})"
    scope.tooltip        "Everything in {0}"
    count                "{0} of {1}"
    phase.indexing       "indexing"
    phase.queued         "queued"
    phase.checking       "checking for changes"
    phase.updating       "updating changed files"
    phase2.checking      "Checking for changes since last time · {0} of {1} files looked at"
    phase.paused         "paused"
    phase.stopped        "stopped"
    phase.done           "done"
    now                  "Now"
    stage.of             "Stage {0} of 4"
    stage.documents      "Documents"
    stage.pictures       "Pictures"
    stage.audio          "Audio"
    stage.video          "Video"
    stage.done           "Done"
    stage.now            "Indexing now"
    stage.paused         "Paused"
    stage.next           "Up next"
    stage.queued         "Queued"
    stage.cloud          "{0} of {1} from the cloud"
    cloud.count          "{0} of {1} cloud files indexed"
    cloud.explain        "Online-only files are downloaded once, read, then made online-only again."
    cloud.onDevice       "{0} on this device for now"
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
  uses      IndexStatusText
  children  IndexStatusText
  how
    decide the phases as tabs, with the open phase's stages under its tab
      because the stages shown must plainly belong to the phase under way; a row of stage cards beside both phases did
        not say which phase they counted (owner, 2026-11-29, choosing design A1 of the redesign)
      rejected an outline around Phase 2's stages, and both phases as one track of eight stages, because the owner
        chose the tabs
    decide the cloud strip counts every file in a cloud folder, kept with the walk's totals
      because the user wants to see how much of their OneDrive is searchable; counting only the online-only files a
        pass downloaded showed nothing after a restart, nothing for files indexed before, and nothing for files kept
        on the device (owner, 2026-11-30)
      rejected counting only online-only files, because that number changes whenever the sync client frees space
    decide a quiet re-walk says it is checking for changes, with how far it got
      because the panel showed Phase 2 complete, every stage done and "queued", while the processor was busy with the
        check, so nothing said what was being worked on (owner, 2026-11-30)
      rejected showing the re-walk as Phase 2 starting over, because the index is not being rebuilt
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
