# Pacing · a higher processor limit moves the CPU target

✅ **Holds.** With Maximum CPU saved at 50% and 300 new notes being indexed ("Indexing in the background", Phase 2 at 19 of 20), pointing at the CPU meter in the index panel shows a tooltip reading "Target 45%". Note on the setup: the slider did not follow the Given's four right-arrow presses; three recorded presses took it from 30% to 60%, and two left-arrow presses brought it back to exactly 50% before Save.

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
- Maximum CPU set to 50% in Settings and saved (3 right-arrow presses reached 60%, then 2 left-arrow presses back to 50%)
- 300 new notes saved in ~/PacingNotes

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum CPU percent”">

5. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press ArrowRight on “Maximum CPU percent”">

6. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press ArrowRight on “Maximum CPU percent”">

7. after: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press ArrowLeft on “Maximum CPU percent”">

8. after: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press ArrowLeft on “Maximum CPU percent”">

9. after: click “Save”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Save”">

10. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Save many text files” in “Tool to run”">

11. after: type “PacingNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “PacingNotes” into “Folder in the home folder, such as Notes”">

12. after: type “300” into “How many, such as 200”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “300” into “How many, such as 200”">

13. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Run tool”">

14. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Run tool”">

15. 👁 watched, click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, click “Tray icon”">

16. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.5 s after click “Tray icon”">

17. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after click “Tray icon”">

18. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tray icon”">

19. 👁 watched, 2.1 s after click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after click “Tray icon”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. 👁 watched, 0.5 s after hover over “CPU”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after hover over “CPU”">

22. 👁 watched, 1 s after hover over “CPU”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after hover over “CPU”">

23. 👁 watched, 1.5 s after hover over “CPU”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after hover over “CPU”">

24. 👁 watched, 2 s after hover over “CPU”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after hover over “CPU”">

25. 👁 watched, 2.5 s after hover over “CPU”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.5 s after hover over “CPU”">

26. 👁 watched, 3.1 s after hover over “CPU”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3.1 s after hover over “CPU”">

**The screen it ended on**, after: hover over “CPU”

<img src="final.png" width="512" alt="a higher processor limit moves the CPU target: the final screen">
