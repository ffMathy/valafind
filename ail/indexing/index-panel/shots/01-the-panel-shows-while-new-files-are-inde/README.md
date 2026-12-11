# IndexPanel · the panel shows while new files are indexed

✅ **Holds.** After saving 300 notes in ~/Notes, the launcher with an empty search box shows the "Index" panel. It has the tabs "Phase 1 · Frequently used" (0 of 0 · done) and "Phase 2 · Home folder" (2 of 4 · indexing) with "50%". The state reads "Indexing in the background" next to a green dot. The CPU meter (93%) and the Disk meter (0.4 MB/s) are shown as progress bars.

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
- 300 new text notes saved in ~/Notes with the desktop tool "Save many text files"

**Steps** (9)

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

6. 👁 watched, 1.1 s after wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after wait 3 s">

7. 👁 watched, 2.1 s after wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after wait 3 s">

8. 👁 watched, 3.1 s after wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after wait 3 s">

9. 👁 watched, 4.1 s after wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.1 s after wait 3 s">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="the panel shows while new files are indexed: the final screen">
