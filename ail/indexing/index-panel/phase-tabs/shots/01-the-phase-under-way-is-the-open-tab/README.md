# PhaseTabs · the phase under way is the open tab

✅ **Holds.** With nothing typed, the launcher's index panel shows two tabs. "Phase 1 · Frequently used" has a green check and "0 of 0 · done". The open "Phase 2 · Home folder" tab has the blue "Now" pill, "71%" and "5 of 7 · indexing"; it is joined to the card below and its total kept growing as the notes were indexed. The line above the stages reads "Everything else, in the same order."

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the phase under way is the open tab
Given Valafind indexes the home folder, no file was used recently, and the user saved 300 new notes in it
When the user opens the launcher with nothing typed while they are indexed, and stays on it (the tabs are in the
launcher's index panel, not in Settings)
Then the tabs read "Phase 1 · Frequently used" with a check and "0 of 0 · done", and "Phase 2 · Home folder" with
"Now", a percentage and a caption such as "16 of 26 · indexing"
And the line above the stages reads "Everything else, in the same order."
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

6. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after wait 1.5 s">

7. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after wait 1.5 s">

8. 👁 watched, 3.1 s after wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after wait 1.5 s">

9. 👁 watched, 4.1 s after wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.1 s after wait 1.5 s">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the phase under way is the open tab: the final screen">
