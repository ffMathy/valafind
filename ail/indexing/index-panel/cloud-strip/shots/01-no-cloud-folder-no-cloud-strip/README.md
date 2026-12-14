# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** With the launcher open and nothing typed, the index panel shows Phase 2 · Home folder as "29 of 30 · indexing". Its stages read only Documents "Indexing now", Pictures "Up next", and Audio and Video "Queued". The panel has no "cloud files indexed" line or cloud strip, and no stage says "from the cloud". This held on every watched screen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no cloud folder, no cloud strip
Given the home folder holds no cloud folder, and the user saved 300 new notes in it
When the user opens the launcher with nothing typed while they are indexed
Then the panel shows no line about cloud files, and no stage says "from the cloud"
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 text notes saved in ~/Notes; the home folder holds no cloud folder

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save many text files” in “Tool to run”">

5. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Notes” into “Folder in the home folder, such as Notes”">

6. after: type “300” into “How many, such as 200”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “300” into “How many, such as 200”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Index status and preferences”">

9. after: click “Cancel”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Cancel”">

10. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. 👁 watched, 1 s after wait 4 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after wait 4 s">

13. 👁 watched, 2.1 s after wait 4 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after wait 4 s">

14. 👁 watched, 3 s after wait 4 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after wait 4 s">

15. 👁 watched, 4 s after wait 4 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 4 s after wait 4 s">

**The screen it ended on**, after: wait 4 s

<img src="final.png" width="512" alt="no cloud folder, no cloud strip: the final screen">
