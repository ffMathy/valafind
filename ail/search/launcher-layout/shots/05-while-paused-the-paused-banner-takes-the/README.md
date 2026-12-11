# LauncherLayout · while paused, the paused banner takes the notice's place

✅ **Holds.** With results shown for "notes about the workshop" (14 results) after pausing indexing at 14 of 16, the paused banner shows under the header reading "Indexing paused — 87% of your files are searchable" with a Resume button. No yellow "Indexing isn’t finished yet, so results may be incomplete" notice appears.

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
- typed “PauseNotes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “notes about the workshop” into “Search files by meaning”
- 300 text notes saved in ~/PauseNotes with the desktop tool, then indexing paused from the tray menu before it finished (87% searchable)

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “PauseNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “PauseNotes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Main menu”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Main menu”">

7. after: click “Main menu”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Main menu”">

8. after: click “Pause indexing”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Pause indexing”">

9. after: click “Main menu”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Main menu”">

10. after: click “Main menu”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Main menu”">

11. after: click “Pause indexing”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Pause indexing”">

12. after: click “Main menu”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Main menu”">

13. after: click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tray icon”">

14. after: click “Pause indexing”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Pause indexing”">

15. after: click “Pause indexing”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Pause indexing”">

16. after: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “notes about the workshop” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="while paused, the paused banner takes the notice's place: the final screen">
