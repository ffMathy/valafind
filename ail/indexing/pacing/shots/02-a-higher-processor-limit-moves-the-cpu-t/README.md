# Pacing · a higher processor limit moves the CPU target

✅ **Holds.** The index panel shows indexing under way (Phase 2, Documents 19 of 21, "Indexing now"). Pointing at the CPU progress bar shows a tooltip reading "Target 45%". That is the target for a 50 % limit (50 minus 5). Note: in Settings, "Maximum CPU" reached 50 % after three right-arrow presses, not four. One press seemed to move it 10 % (the screen and the accessibility tree disagreed about its value between presses), so the slider's 5 %-per-press step may be worth checking.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a higher processor limit moves the CPU target
Given the user opened Settings, moved "Maximum CPU" from 30 % to 50 % (the arrow keys move it 5 % a press, so
four presses of the right arrow, and no more) and pressed Save
When the user then saves 300 new notes, so indexing is under way and the launcher shows the index panel
And, while they are indexed, points at the CPU meter in the index panel (the progress bar "CPU", beside its label)
Then a tooltip reads "Target 45%"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “PacingNotes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- Settings: Maximum CPU saved at 50 % (was 30 %)
- 300 new notes saved in ~/PacingNotes

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Index status and preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Index status and preferences”">

4. after: press ArrowRight on “Maximum CPU”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum CPU”">

5. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press ArrowRight on “Maximum CPU percent”">

6. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press ArrowRight on “Maximum CPU percent”">

7. after: click “Save”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Save”">

8. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Save many text files” in “Tool to run”">

9. after: type “PacingNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “PacingNotes” into “Folder in the home folder, such as Notes”">

10. after: type “300” into “How many, such as 200”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “300” into “How many, such as 200”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

**The screen it ended on**, after: hover over “CPU”

<img src="final.png" width="512" alt="a higher processor limit moves the CPU target: the final screen">
