# IndexPanel · pausing shows in the panel

✅ **Holds.** After choosing "Pause indexing" in the Main menu, the Index panel's state reads "Paused by you" (with an amber dot) and Phase 2's caption reads "7 of 9 · paused", which ends with "· paused".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pausing shows in the panel
When the user chooses "Pause indexing" in the launcher's menu
Then the state reads "Paused by you" and Phase 2's caption ends "· paused"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- 300 new text notes saved in ~/Notes so the Index panel shows while they are indexed

**Steps** (8)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="320" alt="step 2: before: choose “Save many text files” in “Tool to run”">

3. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Notes” into “Folder in the home folder, such as Notes”">

4. before: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “300” into “How many, such as 200”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 2 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 2 s">

7. before: click “Pause indexing”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Pause indexing”">

8. before: click “Pause indexing”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Pause indexing”">

**The screen it ended on**

<img src="final.png" width="480" alt="pausing shows in the panel: the final screen">
