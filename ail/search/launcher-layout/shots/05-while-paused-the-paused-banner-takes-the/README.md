# LauncherLayout · while paused, the paused banner takes the notice's place

✅ **Holds.** With indexing paused by the user at 8 of 10 files, searching "tractor" shows 8 results, and the banner under the header reads "Indexing paused — 80% of your files are searchable" with a Resume button. The yellow "Indexing isn’t finished yet, so results may be incomplete" notice is not shown anywhere.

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
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “2000” into “How many, such as 200”
- typed “tractor” into “Search files by meaning”
- 2000 text notes saved in ~/Notes with the desktop tool, so that indexing was running
- indexing paused from the main menu before every file was searchable (8 of 10 files, 80%, at the search)

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “2000” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “2000” into “How many, such as 200”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5.1 s after click “Run tool”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click “Main menu”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Main menu”">

12. after: click “Pause indexing”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Pause indexing”">

13. after: type “tractor” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “tractor” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="while paused, the paused banner takes the notice's place: the final screen">
