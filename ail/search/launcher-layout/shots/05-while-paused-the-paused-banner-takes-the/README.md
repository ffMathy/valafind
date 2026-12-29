# LauncherLayout · while paused, the paused banner takes the notice's place

✅ **Holds.** With indexing paused by the user at 11 of 13 files, searching "notes about the garden" shows 11 results under the paused banner "Indexing paused — 84% of your files are searchable" (with Resume), and the yellow notice "Indexing isn’t finished yet, so results may be incomplete" is nowhere on the screen.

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
- typed “notes about the garden” into “Search files by meaning”
- 2000 text notes saved in ~/Notes, so that indexing was still running when it was paused
- indexing paused from the main menu with 11 of 13 found files indexed (84% searchable)

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “2000” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “2000” into “How many, such as 200”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: click “Main menu”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Main menu”">

13. after: click “Pause indexing”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Pause indexing”">

14. 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”">

15. 👁 watched, 2 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after type “notes about the garden” into “Search files by meaning”">

16. 👁 watched, 3 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after type “notes about the garden” into “Search files by meaning”">

**The screen it ended on**, after: type “notes about the garden” into “Search files by meaning”

<img src="final.png" width="512" alt="while paused, the paused banner takes the notice's place: the final screen">
