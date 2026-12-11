# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** The launcher opened with Ctrl+Alt+Space and nothing typed while indexing was running ("Indexing in the background", Phase 2 at "16 of 18 · indexing"). The Index panel shows only the phase tabs and the four stage cards: Documents "Indexing now", Pictures "Up next", Audio and Video "Queued". There is no line under the stages saying "… cloud files indexed", no on-device pill, and no stage says "from the cloud". The home folder listing's output was not visible, so I did not see for myself that there is no cloud folder.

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
- 300 text notes saved in the Notes folder in the home folder

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “List the home folder” in “Tool to run”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-03.png" width="320" alt="step 3: before: choose “Save many text files” in “Tool to run”">

4. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Notes” into “Folder in the home folder, such as Notes”">

5. before: type “300” into “How many, such as 200”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “300” into “How many, such as 200”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: click “Index status and preferences”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Index status and preferences”">

8. before: wait 5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 5 s">

9. 👁 watched, 1 s after wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1 s after wait 5 s">

10. 👁 watched, 2.1 s after wait 5 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 2.1 s after wait 5 s">

11. 👁 watched, 3.1 s after wait 5 s<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 3.1 s after wait 5 s">

12. 👁 watched, 4 s after wait 5 s<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 4 s after wait 5 s">

13. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

14. before: click “Tap”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Tap”">

15. before: wait 1.5 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="no cloud folder, no cloud strip: the final screen">
