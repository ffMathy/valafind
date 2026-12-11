# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** With the launcher open and nothing typed, the index panel shows "Indexing in the background" and Phase 2 "9 of 11 · indexing". Its four stages read only Documents "Indexing now", Pictures "Up next", and Audio and Video "Queued". There is no "… cloud files indexed" line, no "on this device" pill, no explanation about online-only files, and no stage says "from the cloud". The home-folder listing was cut off; every entry it showed is under ~/Notes, so no cloud folder appeared.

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
- 300 new text notes saved in ~/Notes (note-1.txt … note-300.txt) with the desktop tool 'Save many text files'

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: wait 1.5 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 1.5 s">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, choose “Save many text files” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, choose “Save many text files” in “Tool to run”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Notes” into “Folder in the home folder, such as Notes”">

13. after: type “300” into “How many, such as 200”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “300” into “How many, such as 200”">

14. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Run tool”">

15. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after click “Run tool”">

16. 👁 watched, wait 3 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, wait 3 s">

17. 👁 watched, 1.6 s after wait 3 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after wait 3 s">

18. 👁 watched, 3.1 s after wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3.1 s after wait 3 s">

19. 👁 watched, 4.6 s after wait 3 s<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4.6 s after wait 3 s">

20. 👁 watched, choose “List the home folder” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, choose “List the home folder” in “Tool to run”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1.1 s after click “Run tool”">

23. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.1 s after click “Run tool”">

24. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="no cloud folder, no cloud strip: the final screen">
