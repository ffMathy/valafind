# StageCards · the stages count the files of the phase under way

✅ **Holds.** With the launcher open and nothing typed, the Phase 2 · Home folder tab ("Now", "18 of 20 · indexing") is open above four stage cards: "Stage 1 of 4" Documents, "Stage 2 of 4" Pictures, "Stage 3 of 4" Audio, "Stage 4 of 4" Video. Each shows a done-of-total count (Documents "18 of 20", the others "0 of 0"). Over the watched screens the Documents count grew as files were indexed: 15 of 17 → 16 of 18 → 17 of 18 → 17 of 19 → 18 of 20.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the stages count the files of the phase under way
Given the user saved 300 new notes in the home folder
When the user opens the launcher with nothing typed while they are indexed
Then under the tab of the phase under way are the stages "Documents", "Pictures", "Audio" and "Video", each "Stage 1
of 4" to "Stage 4 of 4", with how many of its files are done, such as "16 of 26", growing as files are done
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 new text notes saved in the home folder's Notes folder with the "Save many text files" desktop tool

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 1 s after click “Index status and preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Index status and preferences”">

7. 👁 watched, 2.1 s after click “Index status and preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Index status and preferences”">

8. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

9. after: click “Index status and preferences”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Index status and preferences”">

10. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Tap”">

11. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Tap”">

12. 👁 watched, wait 1 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, wait 1 s">

13. 👁 watched, 1.5 s after wait 1 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after wait 1 s">

14. 👁 watched, 3 s after wait 1 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after wait 1 s">

15. 👁 watched, 4.5 s after wait 1 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 4.5 s after wait 1 s">

16. 👁 watched, 6.1 s after wait 1 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 6.1 s after wait 1 s">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the stages count the files of the phase under way: the final screen">
