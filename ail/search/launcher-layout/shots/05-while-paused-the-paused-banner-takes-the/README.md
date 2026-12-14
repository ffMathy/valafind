# LauncherLayout · while paused, the paused banner takes the notice's place

✅ **Holds.** With indexing paused at 75% and the question "notes about tractor parts" asked, results show under a banner reading "Indexing paused — 75% of your files are searchable" with a Resume button. No yellow "Indexing isn’t finished yet, so results may be incomplete" notice is anywhere on the screen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while paused, the paused banner takes the notice's place
Given the user paused indexing before every file was searchable
When the user searches for anything
Then the paused banner shows, with how much is searchable, and the yellow notice does not
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Bulk” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “notes about tractor parts” into “Search files by meaning”
- 300 text notes saved in ~/Bulk, indexing paused from the main menu while Phase 2 was at 6 of 8 documents

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Bulk” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Bulk” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Main menu”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Main menu”">

7. after: click “Pause indexing”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Pause indexing”">

**The screen it ended on**, after: type “notes about tractor parts” into “Search files by meaning”

<img src="final.png" width="512" alt="while paused, the paused banner takes the notice's place: the final screen">
