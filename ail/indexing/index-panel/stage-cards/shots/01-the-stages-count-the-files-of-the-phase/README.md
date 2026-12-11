# StageCards · the stages count the files of the phase under way

✅ **Holds.** Under the open tab "Phase 2 · Home folder" (marked "Now") are four stage cards: "Stage 1 of 4" Documents, "Stage 2 of 4" Pictures, "Stage 3 of 4" Audio and "Stage 4 of 4" Video. Each shows how many of its files are done, such as "18 of 20" with 90% for Documents and "0 of 0" for the others. While the notes were indexed, the Documents count grew from 5 of 7 to 9 of 10, 14 of 16, 16 of 18, 17 of 18 and 18 of 20.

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
- 300 new text notes saved in the home folder's "Notes" folder with the desktop tool "Save many text files"

**Steps** (29)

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

6. 👁 watched, 0.9 s after click “Index status and preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.9 s after click “Index status and preferences”">

7. 👁 watched, 1.7 s after click “Index status and preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.7 s after click “Index status and preferences”">

8. 👁 watched, 2.5 s after click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.5 s after click “Index status and preferences”">

9. 👁 watched, 3.3 s after click “Index status and preferences”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.3 s after click “Index status and preferences”">

10. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

11. after: click “Index status and preferences”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Index status and preferences”">

12. 👁 watched, 0.7 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.7 s after click “Tap”">

13. 👁 watched, 1.3 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.3 s after click “Tap”">

14. 👁 watched, 1.8 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.8 s after click “Tap”">

15. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after click “Tap”">

16. 👁 watched, wait 1 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, wait 1 s">

17. 👁 watched, 1.6 s after wait 1 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after wait 1 s">

18. 👁 watched, 3 s after wait 1 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after wait 1 s">

19. 👁 watched, 4.6 s after wait 1 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4.6 s after wait 1 s">

20. 👁 watched, 6 s after wait 1 s<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 6 s after wait 1 s">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. 👁 watched, 2.1 s after wait 1 s<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after wait 1 s">

23. 👁 watched, 4.1 s after wait 1 s<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 4.1 s after wait 1 s">

24. 👁 watched, 6.1 s after wait 1 s<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 6.1 s after wait 1 s">

25. 👁 watched, wait 1 s<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, wait 1 s">

26. 👁 watched, 2.5 s after wait 1 s<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.5 s after wait 1 s">

27. 👁 watched, 5 s after wait 1 s<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 5 s after wait 1 s">

28. 👁 watched, 7.6 s after wait 1 s<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 7.6 s after wait 1 s">

29. 👁 watched, 10 s after wait 1 s<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 10 s after wait 1 s">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="the stages count the files of the phase under way: the final screen">
