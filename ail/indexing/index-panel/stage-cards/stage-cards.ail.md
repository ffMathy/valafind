# The stage cards

The four stages of the open phase (documents, pictures, audio, video), each with its status and how many of its
files are done.

```ail
node StageCards : view   level: 2-experience
  why   Within a phase, files are indexed kind by kind; the user must see which kind
        is being worked on and what comes next.   <- IndexPanel
  what
    Scenario: the stages count the files of the phase under way
      Given the user saved 300 new notes in the home folder
      When the user opens the launcher with nothing typed while they are indexed
      Then under the tab of the phase under way are the stages "Documents", "Pictures", "Audio" and "Video", each "Stage 1
        of 4" to "Stage 4 of 4", with how many of its files are done, such as "16 of 26", growing as files are done
    The stages are documents, pictures, audio and video, in that order, joined by arrows. Each shows "Stage n of 4", its
      name, a status, "done of total" with its percentage, and a bar. The status is "Done" once every file of the
      stage is, "Indexing now" for the stage the phase is on, "Paused" for that stage while indexing is paused, "Up
      next" for the one after it and "Queued" for the rest; in a phase that has not started, every stage is "Queued".
      A stage with files in cloud folders (OneDrive, Dropbox and the like) says how many of them are done: "3 of 12
      from the cloud".
    The Documents stage's tooltip counts the indexed files by type, in the filter chips' groups, without overlap:
      Documents (with plain text), PDFs, Spreadsheets, Slides, Mail, Code (with notebooks), Images, Media (audio and
      video) and Other (with archives); empty groups are left out.
  look
    A stage card: the four share the width equally; corners of 10, 12 by 14 padding, hairline border, white; the stage
      the phase is on has a 2-wide blue border and a pale blue fill. From the top: "Stage n of 4" in grey semibold 11;
      the name in semibold 13.5; the status pill at the left (semibold 11, pale green with dark green text for "Done",
      blue with white text for "Indexing now", amber for "Paused", light grey with grey text otherwise); the done
      count in semibold 20, "of total" in grey 12.5 and the percentage in semibold 12.5 at the right; a 6-tall bar,
      green once done, blue otherwise; the cloud line in grey 12 after a teal cloud icon. Stages not yet started have
      their names and numbers in the dim grey of secondary text (#55555C on Linux) instead of near-black.
  copy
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
  uses      StageTexts
  sources
    driven on Linux (Xvfb, openbox) 2026-11-25: "Documents 5" then "16" while 25 notes were indexed
    GitHub PR #12 (counts per type)
    src/Valafind.App/Views/Common/IndexPanelView.axaml, src/Valafind.App/Views/Linux/LinuxLauncherView.axaml (colours)
```
