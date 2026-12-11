# The cloud strip

How many of the files in cloud folders (OneDrive, Dropbox and the like) are indexed, and how many are on the disk
for now.

```ail
node CloudStrip : view   level: 2-experience
  why   The user wants to know how much of their cloud storage is searchable, and
        that indexing does not leave online-only files on the disk.   <- IndexPanel
  what
    Scenario: no cloud folder, no cloud strip
      Given the home folder holds no cloud folder, and the user saved 300 new notes in it
      When the user opens the launcher with nothing typed while they are indexed
      Then the panel shows no line about cloud files, and no stage says "from the cloud"
    When the open phase has files in cloud folders, a strip under the stages says "3 of 12 cloud files indexed" with a
      bar, explains "Online-only files are downloaded once, read, then made online-only again.", and, while any are on
      the disk, "5 on this device for now". Without files in cloud folders the strip is hidden.
  look
    The cloud strip runs along the bottom of the card behind a pale teal hairline, on a pale teal fill: a teal cloud
      icon, the count with the indexed number in bold, a 100-wide 6-tall teal bar, the explanation in grey, and at the
      right the "on this device" pill, white with a pale teal border, in semibold teal text.
  copy
    cloud.count          "{0} of {1} cloud files indexed"
    cloud.explain        "Online-only files are downloaded once, read, then made online-only again."
    cloud.onDevice       "{0} on this device for now"
  how
    decide the cloud strip counts every file in a cloud folder, kept with the walk's totals
      because the user wants to see how much of their OneDrive is searchable; counting only the online-only files a
        pass downloaded showed nothing after a restart, nothing for files indexed before, and nothing for files kept
        on the device (owner, 2026-11-30)
      rejected counting only online-only files, because that number changes whenever the sync client frees space
  uses      StageTexts
  sources
    Redesign of the index panel, 2026-11-29 (the cloud strip)
    src/Valafind.App/Views/Common/IndexPanelView.axaml, src/Valafind.App/Views/Linux/LinuxLauncherView.axaml (colours)
```
