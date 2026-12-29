# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** With nothing typed, the launcher shows "Indexing in the background" and Phase 2 "34 of 35 · indexing" while the 300 saved notes are being indexed. The panel has no line about cloud files under the stages. The four stages read only "Indexing now", "Up next", "Queued" and "Queued", and none says "from the cloud". On the Given: the home listing's status shows only 40 entries, all in ~/Notes, and no cloud folder was made during this run; the rest of the listing was not visible.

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
- 300 text notes saved in ~/Notes (note-N.txt), a plain folder of the home folder

**Steps** (30)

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

8. 👁 watched, 1.1 s after click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after click “Index status and preferences”">

9. 👁 watched, 2 s after click “Index status and preferences”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Index status and preferences”">

10. 👁 watched, 3 s after click “Index status and preferences”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Index status and preferences”">

11. 👁 watched, 4 s after click “Index status and preferences”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 4 s after click “Index status and preferences”">

12. 👁 watched, 5 s after click “Index status and preferences”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 5 s after click “Index status and preferences”">

13. 👁 watched, click “Cancel”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Cancel”">

14. 👁 watched, 1 s after click “Cancel”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Cancel”">

15. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

16. after: click “Index status and preferences”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Index status and preferences”">

17. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Tap”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Tap”">

20. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Tap”">

21. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after click “Tap”">

22. 👁 watched, 3.1 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3.1 s after click “Tap”">

23. 👁 watched, 3.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.5 s after click “Tap”">

24. 👁 watched, 4 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 4 s after click “Tap”">

25. after: click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Tap”">

26. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “List the home folder” in “Tool to run”">

27. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.6 s after click “Run tool”">

28. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after click “Run tool”">

29. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after click “Run tool”">

30. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="no cloud folder, no cloud strip: the final screen">
