# PhaseTabs · the phase under way is the open tab

✅ **Holds.** In the launcher's index panel with nothing typed, Phase 1's tab shows a check, "Phase 1 · Frequently used" and "0 of 0 · done". Phase 2's tab is open and shows "Phase 2 · Home folder", a blue "Now" pill, "33%" and "1 of 3 · indexing". The line above the stages reads "Everything else, in the same order."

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
- typed “300” into “How many, such as 200”
- typed “Notes” into “Folder in the home folder, such as Notes”
- 300 new text notes saved in ~/Notes with the desktop tool, with no file used recently

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “300” into “How many, such as 200”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “300” into “How many, such as 200”">

4. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Notes” into “Folder in the home folder, such as Notes”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after click “Run tool”">

11. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.5 s after click “Run tool”">

12. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the phase under way is the open tab: the final screen">
