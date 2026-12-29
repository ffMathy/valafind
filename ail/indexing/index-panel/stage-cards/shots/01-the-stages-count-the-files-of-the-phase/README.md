# StageCards · the stages count the files of the phase under way

✅ **Holds.** Under the open tab "Phase 2 · Home folder" (Now, indexing) are the stages Documents, Pictures, Audio and Video, labelled "Stage 1 of 4" to "Stage 4 of 4", each with a done count. Documents ("Indexing now") grew from "2 of 4" through "3 of 5", "4 of 6" and "5 of 7" to "7 of 9" as files were indexed; the other three show "0 of 0", as only notes were saved.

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
- 300 new text notes saved in ~/Notes in the home folder with the desktop tool "Save many text files"

**Steps** (15)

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

6. 👁 watched, 1.1 s after wait 0.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after wait 0.5 s">

7. 👁 watched, 2 s after wait 0.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after wait 0.5 s">

8. 👁 watched, 3.1 s after wait 0.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after wait 0.5 s">

9. 👁 watched, 4.1 s after wait 0.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.1 s after wait 0.5 s">

10. 👁 watched, 5.1 s after wait 0.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 5.1 s after wait 0.5 s">

11. 👁 watched, 6.1 s after wait 0.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 6.1 s after wait 0.5 s">

12. 👁 watched, 7.1 s after wait 0.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 7.1 s after wait 0.5 s">

13. 👁 watched, 8 s after wait 0.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 8 s after wait 0.5 s">

14. 👁 watched, 9 s after wait 0.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 9 s after wait 0.5 s">

15. 👁 watched, 10 s after wait 0.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 10 s after wait 0.5 s">

**The screen it ended on**, after: wait 0.5 s

<img src="final.png" width="512" alt="the stages count the files of the phase under way: the final screen">
