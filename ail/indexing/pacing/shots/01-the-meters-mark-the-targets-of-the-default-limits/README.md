# Pacing · the meters mark the targets of the default limits

✅ **Holds.** With Settings at their starting limits (Maximum CPU 30 %, disk 25 %) and indexing under way after saving 300 notes, hovering the CPU meter showed a tooltip "Target 27%". Hovering the Disk meter now shows a tooltip "Target 22%".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the meters mark the targets of the default limits
Given the limits in Settings are 30 % processor and 25 % disk busy, as they start
And the user saved new files, so indexing is under way and the launcher shows the index panel
When the user points at the CPU meter
Then a tooltip reads "Target 27%"
When the user points at the Disk meter
Then a tooltip reads "Target 22%"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 text notes saved in ~/Notes to start indexing

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “300” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “300” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: click “Cancel”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Cancel”">

6. before: click “Tray icon”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Tray icon”">

7. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. before: hover over “CPU”<br>
   <img src="step-08.png" width="320" alt="step 8: before: hover over “CPU”">

9. before: hover over “CPU”<br>
   <img src="step-09.png" width="320" alt="step 9: before: hover over “CPU”">

10. before: hover over “Disk”<br>
   <img src="step-10.png" width="320" alt="step 10: before: hover over “Disk”">

11. before: hover over “Disk”<br>
   <img src="step-11.png" width="320" alt="step 11: before: hover over “Disk”">

**The screen it ended on**

<img src="final.png" width="480" alt="the meters mark the targets of the default limits: the final screen">
