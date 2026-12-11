# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** With the launcher open and nothing typed, Phase 2 shows "57 of 59 · indexing" and Documents shows "Indexing now". The panel holds only the phase tabs and four stage cards. There is no line saying "… cloud files indexed" and no stage says "from the cloud". The home folder listing showed only ~/Notes and no cloud folder. The Notes files were still arriving (totals went from 33 to 46 to 59), so not all 300 had joined the totals yet.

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
- 300 text notes saved in ~/Notes with 'Save many text files'; the home folder has no cloud folder

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: wait 1.5 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 1.5 s">

5. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save many text files” in “Tool to run”">

6. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Notes” into “Folder in the home folder, such as Notes”">

7. after: type “300” into “How many, such as 200”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “300” into “How many, such as 200”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. 👁 watched, 2.5 s after wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after wait 5 s">

12. 👁 watched, 5.1 s after wait 5 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 5.1 s after wait 5 s">

13. 👁 watched, 7.6 s after wait 5 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 7.6 s after wait 5 s">

14. 👁 watched, wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, wait 15 s">

15. 👁 watched, 5.1 s after wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 5.1 s after wait 15 s">

16. 👁 watched, wait 20 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, wait 20 s">

17. 👁 watched, 5 s after wait 20 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 5 s after wait 20 s">

18. 👁 watched, choose “List the home folder” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, choose “List the home folder” in “Tool to run”">

19. after: wait 5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 5 s">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 3 s">

22. 👁 watched, 5 s after wait 20 s<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 5 s after wait 20 s">

23. 👁 watched, click “Close”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, click “Close”">

24. after: wait 20 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 20 s">

25. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-25.png" width="512" alt="step 25: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="no cloud folder, no cloud strip: the final screen">
