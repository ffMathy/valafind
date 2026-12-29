# StageCards · the stages count the files of the phase under way

✅ **Holds.** With nothing typed, the open tab "Phase 2 · Home folder" (Now, indexing) shows "Stage 1 of 4" Documents, "Stage 2 of 4" Pictures, "Stage 3 of 4" Audio and "Stage 4 of 4" Video, each with its done count. Documents, "Indexing now", grew from "11 of 13" through 12 of 14, 13 of 15 and 14 of 16 to "16 of 18"; the other three show "0 of 0". Worth a reviewer's look, though the Then doesn't state it: the total stayed 2 ahead of the done count instead of showing the 300 saved notes.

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
- 300 text notes saved in the Notes folder of the home folder

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after click “Run tool”">

7. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after click “Run tool”">

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5.1 s after click “Run tool”">

10. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6 s after click “Run tool”">

11. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 7 s after click “Run tool”">

12. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 8.1 s after click “Run tool”">

13. 👁 watched, 9.1 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 9.1 s after click “Run tool”">

14. 👁 watched, 10 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 10 s after click “Run tool”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: click “Close”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Close”">

17. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after click “Tap”">

20. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “Tap”">

21. 👁 watched, 4.1 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 4.1 s after click “Tap”">

22. 👁 watched, 5 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 5 s after click “Tap”">

23. 👁 watched, 6 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 6 s after click “Tap”">

24. 👁 watched, 7 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 7 s after click “Tap”">

25. 👁 watched, 8 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 8 s after click “Tap”">

26. 👁 watched, 9 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 9 s after click “Tap”">

27. 👁 watched, 10.1 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 10.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the stages count the files of the phase under way: the final screen">
