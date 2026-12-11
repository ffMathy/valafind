# StageCards · the stages count the files of the phase under way

✅ **Holds.** With nothing typed, the launcher shows the open 'Phase 2 · Home folder' tab (Now). Under it are the stages 'Stage 1 of 4' Documents (Indexing now), 'Stage 2 of 4' Pictures (Up next), 'Stage 3 of 4' Audio and 'Stage 4 of 4' Video (Queued). Each shows done of total: Documents grew from '12 of 14' (85%) to '13 of 15' (86%) as files were indexed, and the others show '0 of 0'.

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
- 300 text notes saved in ~/Notes with the desktop tool 'Save many text files'

**Steps** (17)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “300” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “300” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: click “Index status and preferences”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Index status and preferences”">

6. 👁 watched, 0.9 s after click “Index status and preferences”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 0.9 s after click “Index status and preferences”">

7. 👁 watched, 1.7 s after click “Index status and preferences”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.7 s after click “Index status and preferences”">

8. 👁 watched, 2.4 s after click “Index status and preferences”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2.4 s after click “Index status and preferences”">

9. 👁 watched, 3.2 s after click “Index status and preferences”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 3.2 s after click “Index status and preferences”">

10. 👁 watched, click “Cancel”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, click “Cancel”">

11. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

12. before: click “Tap”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Tap”">

13. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 0.8 s after click “Tap”">

14. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.6 s after click “Tap”">

15. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2.5 s after click “Tap”">

16. 👁 watched, 3.2 s after click “Tap”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 3.2 s after click “Tap”">

17. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 4 s after click “Tap”">

**The screen it ended on**

<img src="final.png" width="480" alt="the stages count the files of the phase under way: the final screen">
