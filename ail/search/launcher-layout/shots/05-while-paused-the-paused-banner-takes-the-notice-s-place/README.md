# LauncherLayout · while paused, the paused banner takes the notice's place

✅ **Holds.** Indexing was paused at 88% (the panel shows "Paused by you" and Documents 16 of 18). After searching "notes about the garden", 16 results are listed. Under the header the paused banner reads "Indexing paused — 88% of your files are searchable" with a Resume button, and no yellow "Indexing isn’t finished yet, so results may be incomplete" notice appears.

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
- typed “300” into “How many, such as 200”
- typed “notes about the garden” into “Search files by meaning”
- 300 notes saved in ~/Notes with the desktop tool, then indexing paused from the Main menu before they were all searchable (88%)

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “300” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “300” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: click “Main menu”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Main menu”">

6. before: click “Main menu”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Main menu”">

7. before: click “Pause indexing”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Pause indexing”">

8. before: click “Main menu”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Main menu”">

9. before: click “Main menu”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Main menu”">

10. before: click “Pause indexing”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Pause indexing”">

11. before: click “Main menu”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Main menu”">

12. before: wait 0.8 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 0.8 s">

13. before: click “Pause indexing”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Pause indexing”">

14. before: click “Pause indexing”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Pause indexing”">

15. before: type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “notes about the garden” into “Search files by meaning”">

16. before: wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="while paused, the paused banner takes the notice's place: the final screen">
