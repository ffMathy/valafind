# IndexPanel · the panel shows while new files are indexed

✅ **Holds.** With the launcher opened by Ctrl+Alt+Space and nothing typed, the "Index" panel shows two tabs. One is "Phase 1 · Frequently used" ("0 of 0 · done"). The other is "Phase 2 · Home folder" ("10 of 12 · indexing", marked "Now" with "83%"). The state reads "Indexing in the background" after a green dot. The CPU meter reads 62% and the Disk meter 0.5 MB/s, each a progress bar. Caveat: I did not see the app say "Up to date" before saving the notes, so that part of the Given was assumed, not seen. Phase 2 counts only 12 files so far against the 300 notes saved, which the scenario does not check.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the panel shows while new files are indexed
Given Valafind was up to date and the user saved 300 new notes in the home folder
When the user opens the launcher with nothing typed
Then the "Index" panel shows the tabs "Phase 1 · Frequently used" and "Phase 2 · Home folder" with a percentage,
the state "Indexing in the background" with the CPU and Disk meters
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 new text notes saved in ~/Notes with the "Save many text files" tool

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Close”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Close”">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="the panel shows while new files are indexed: the final screen">
