# PhaseTabs · the phase under way is the open tab

✅ **Holds.** With the launcher open and nothing typed, the index panel shows these tabs. "Phase 1 · Frequently used" has a green check and the caption "0 of 0 · done". "Phase 2 · Home folder" is the open tab, joined to the card, with a blue "Now" pill, "77%" and the caption "7 of 9 · indexing". The line above the four stages reads "Everything else, in the same order." Over the watched screens Phase 2's count and total rose as the notes were picked up (5 of 7, 6 of 7, 6 of 8, 7 of 9).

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
- 300 new text notes saved in ~/Notes with the desktop tool, while no file had been used recently

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “300” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “300” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: click “Up to date”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Up to date”">

6. before: wait 1.5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1.5 s">

7. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.1 s after wait 1.5 s">

8. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2 s after wait 1.5 s">

9. 👁 watched, 3.1 s after wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 3.1 s after wait 1.5 s">

10. 👁 watched, 4.1 s after wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 4.1 s after wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the phase under way is the open tab: the final screen">
