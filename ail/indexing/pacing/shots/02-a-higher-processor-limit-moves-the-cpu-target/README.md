# Pacing · a higher processor limit moves the CPU target

✅ **Holds.** After saving Maximum CPU at 50 and saving 300 notes, the launcher's index panel shows indexing under way ("Indexing in the background", Phase 2 16 of 17). Pointing at the CPU progress bar shows a tooltip reading "Target 45%".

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
- typed “Notes300” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- Maximum CPU set from 30 % to 50 % in Settings and saved
- 300 text notes saved in ~/Notes300

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: click “Preferences”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Preferences”">

3. before: click “Main menu”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Main menu”">

4. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-04.png" width="320" alt="step 4: before: press ArrowRight on “Maximum CPU percent”">

5. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="320" alt="step 5: before: press ArrowRight on “Maximum CPU percent”">

6. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-06.png" width="320" alt="step 6: before: press ArrowRight on “Maximum CPU percent”">

7. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-07.png" width="320" alt="step 7: before: choose “Save many text files” in “Tool to run”">

8. before: type “Notes300” into “Folder in the home folder, such as Notes”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Notes300” into “Folder in the home folder, such as Notes”">

9. before: type “300” into “How many, such as 200”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “300” into “How many, such as 200”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: click “Tray icon”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Tray icon”">

12. before: wait 1.5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 1.5 s">

13. before: hover over “CPU”<br>
   <img src="step-13.png" width="320" alt="step 13: before: hover over “CPU”">

14. before: hover over “CPU”<br>
   <img src="step-14.png" width="320" alt="step 14: before: hover over “CPU”">

15. 👁 watched, 0.5 s after hover over “CPU”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 0.5 s after hover over “CPU”">

16. 👁 watched, 1 s after hover over “CPU”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 1 s after hover over “CPU”">

17. 👁 watched, 1.6 s after hover over “CPU”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 1.6 s after hover over “CPU”">

18. 👁 watched, 2.1 s after hover over “CPU”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 2.1 s after hover over “CPU”">

**The screen it ended on**

<img src="final.png" width="480" alt="a higher processor limit moves the CPU target: the final screen">
