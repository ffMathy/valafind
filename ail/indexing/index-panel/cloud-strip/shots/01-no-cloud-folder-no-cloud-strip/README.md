# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** I opened the launcher with Ctrl+Alt+Space and typed nothing. The index panel shows Phase 2 · Home folder at "93 of 95 · indexing", with Documents marked "Indexing now" and Pictures, Audio and Video "Up next"/"Queued". There is no cloud strip: no "cloud files indexed" count, no "Online-only files…" explanation and no "on this device" pill. No stage text says "from the cloud". The home folder listing showed ~/Notes with the saved notes and no OneDrive, Dropbox or Google Drive folder.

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
- 300 text notes saved as ~/Notes/note-1.txt … note-300.txt in a home folder with no cloud folder

**Steps** (38)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “List the home folder” in “Tool to run”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: wait 1.5 s<br>
   <img src="step-03.png" width="320" alt="step 3: before: wait 1.5 s">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, choose “Save many text files” in “Tool to run”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, choose “Save many text files” in “Tool to run”">

11. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Notes” into “Folder in the home folder, such as Notes”">

12. before: type “300” into “How many, such as 200”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “300” into “How many, such as 200”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1 s after click “Run tool”">

15. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2 s after click “Run tool”">

16. 👁 watched, wait 3 s<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, wait 3 s">

17. 👁 watched, 1.6 s after wait 3 s<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 1.6 s after wait 3 s">

18. 👁 watched, 3.1 s after wait 3 s<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 3.1 s after wait 3 s">

19. 👁 watched, 4.6 s after wait 3 s<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 4.6 s after wait 3 s">

20. 👁 watched, 6.1 s after wait 3 s<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 6.1 s after wait 3 s">

21. before: wait 10 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 10 s">

22. 👁 watched, 2.6 s after wait 10 s<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 2.6 s after wait 10 s">

23. 👁 watched, 5.1 s after wait 10 s<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 5.1 s after wait 10 s">

24. 👁 watched, 7.6 s after wait 10 s<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 7.6 s after wait 10 s">

25. 👁 watched, 10 s after wait 10 s<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 10 s after wait 10 s">

26. before: wait 30 s<br>
   <img src="step-26.png" width="320" alt="step 26: before: wait 30 s">

27. 👁 watched, click “Close”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, click “Close”">

28. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-28.png" width="320" alt="step 28: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

29. before: click “Tap”<br>
   <img src="step-29.png" width="320" alt="step 29: before: click “Tap”">

30. before: wait 1.5 s<br>
   <img src="step-30.png" width="320" alt="step 30: before: wait 1.5 s">

31. before: wait 30 s<br>
   <img src="step-31.png" width="320" alt="step 31: before: wait 30 s">

32. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-32.png" width="320" alt="step 32: before: choose “List the home folder” in “Tool to run”">

33. before: click “Run tool”<br>
   <img src="step-33.png" width="320" alt="step 33: before: click “Run tool”">

34. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 1 s after click “Run tool”">

35. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 2 s after click “Run tool”">

36. 👁 watched, wait 60 s<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, wait 60 s">

37. before: wait 60 s<br>
   <img src="step-37.png" width="320" alt="step 37: before: wait 60 s">

38. before: wait 60 s<br>
   <img src="step-38.png" width="320" alt="step 38: before: wait 60 s">

**The screen it ended on**

<img src="final.png" width="480" alt="no cloud folder, no cloud strip: the final screen">
