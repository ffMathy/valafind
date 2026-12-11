# The phase tabs

The index panel's two phases, as tabs: which one is under way, what it covers and how far it got. The open tab
opens into the card that holds its stages.

```ail
node PhaseTabs : view   level: 2-experience
  why   Indexing has two phases, the files used most and then everything else; the
        user must see which one runs and how far it is.   <- IndexPanel
  what
    Scenario: the phase under way is the open tab
      Given Valafind indexes the home folder, no file was used recently, and the user saved 300 new notes in it
      When the user opens the launcher with nothing typed while they are indexed, and stays on it (the tabs are in the
        launcher's index panel, not in Settings)
      Then the tabs read "Phase 1 · Frequently used" with a check and "0 of 0 · done", and "Phase 2 · Home folder" with
        "Now", a percentage and a caption such as "16 of 26 · indexing"
      And the line above the stages reads "Everything else, in the same order."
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
    While a quiet re-walk runs (the check for changes made while Valafind was not running, or the daily re-walk), Phase
      2's caption word is "checking for changes" and the line above its stages reads "Checking for changes since last
      time · 1,204 of 83,333 files looked at", the second number being the last walk's total.
  look
    Under it the two tabs in a row 6 apart, Phase 1's two fifths of the width and Phase 2's the rest: each has corners of 10 at
      the top only, a hairline border, 10 by 14 padding, a 22-wide circle (green with a white check once done, blue with
      a white "1" or "2" while under way, white with a grey ring and grey number before), the name in semibold 12.5 and
      the caption in grey 11.5 under it. A closed tab is light grey; the open tab is white, has a 3-tall blue line along
      its top, has no border at its bottom, so it opens into the card, and Phase 2's open tab shows a blue "Now"
      pill and its percentage at its right.
    The card: white, hairline border, corners of 12 at the bottom; its top edge is the tabs' bottom edges. Inside, 16 apart from the
      edges: the phase's line in 12.5, then the four stage cards in a row, 6 apart, with a grey chevron between each.
  copy
    phase1               "Phase 1 · Frequently used"
    phase2               "Phase 2 · {0}"
    phase1.intro         "The files you use most, kind by kind."
    phase2.intro         "Everything else, in the same order."
    scope.home           "Home folder"
    scope.folders        "{0} folders"
    scope.tooltip.home   "Everything in your home folder ({0})"
    scope.tooltip        "Everything in {0}"
    phase.indexing       "indexing"
    phase.queued         "queued"
    phase.checking       "checking for changes"
    phase.updating       "updating changed files"
    phase2.checking      "Checking for changes since last time · {0} of {1} files looked at"
    phase.paused         "paused"
    phase.stopped        "stopped"
    phase.done           "done"
    now                  "Now"
  how
    decide the phases as tabs, with the open phase's stages under its tab
      because the stages shown must plainly belong to the phase under way; a row of stage cards beside both phases did
        not say which phase they counted (owner, 2026-11-29, choosing design A1 of the redesign)
      rejected an outline around Phase 2's stages, and both phases as one track of eight stages, because the owner
        chose the tabs
    decide a quiet re-walk says it is checking for changes, with how far it got
      because the panel showed Phase 2 complete, every stage done and "queued", while the processor was busy with the
        check, so nothing said what was being worked on (owner, 2026-11-30)
      rejected showing the re-walk as Phase 2 starting over, because the index is not being rebuilt
  uses      IndexStatusText, StageCards, CloudStrip
  sources
    driven on Linux (Xvfb, openbox) 2026-11-25: 25 notes saved; "Phase 1 · Frequently used ✓ 0 / 0 files", "Phase 2 · Home folder 0%", then "26 of 27 · indexing 96%"
    src/Valafind.App/Views/Common/IndexPanelView.axaml, src/Valafind.App/Views/Linux/LinuxLauncherView.axaml (colours)
```
