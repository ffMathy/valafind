# CloudStrip · no cloud folder, no cloud strip

✅ **Holds.** With nothing typed, the launcher's index panel says "Indexing in the background" while Phase 2 walks the home folder ("Checking for changes since last time · 300 of 0 files looked at"). The stages read only Documents, Pictures, Audio and Video with "Done" and "0 of 0". No line mentions cloud files and no stage says "from the cloud", on this screen or the ones I watched. Settings lists no folder, and the home listing showed only the note folders, with no cloud folder.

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
- chose “List folders in Valafind's settings” in “Tool to run”
- typed “Notes more” into “Folder in the home folder, such as Notes”
- 300 notes saved in ~/Notes
- 300 more notes saved in ~/Notes more
- home folder holds no cloud folder (no OneDrive, Dropbox or Google Drive)

**Steps** (36)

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

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 20 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 20 s">

11. after: wait 30 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 30 s">

12. after: wait 30 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 30 s">

13. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “List the home folder” in “Tool to run”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 30 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 30 s">

16. after: wait 30 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 30 s">

17. after: wait 60 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 60 s">

18. after: choose “List folders in Valafind's settings” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “List folders in Valafind's settings” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 5 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 5 s">

21. after: click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tray icon”">

22. after: click “Index status and preferences”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Index status and preferences”">

23. after: click “Cancel”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Cancel”">

24. after: click “Tray icon”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tray icon”">

25. after: click “Up to date”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Up to date”">

26. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “Save many text files” in “Tool to run”">

27. after: type “Notes more” into “Folder in the home folder, such as Notes”<br>
   <img src="step-27.png" width="512" alt="step 27: after: type “Notes more” into “Folder in the home folder, such as Notes”">

28. after: type “300” into “How many, such as 200”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “300” into “How many, such as 200”">

29. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.6 s after click “Run tool”">

30. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3.1 s after click “Run tool”">

31. 👁 watched, 4.6 s after click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 4.6 s after click “Run tool”">

32. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 6.1 s after click “Run tool”">

33. after: click “Run tool”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Run tool”">

34. 👁 watched, 3 s after wait 15 s<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 3 s after wait 15 s">

35. 👁 watched, 6.1 s after wait 15 s<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 6.1 s after wait 15 s">

36. 👁 watched, 9.1 s after wait 15 s<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 9.1 s after wait 15 s">

**The screen it ended on**, after: wait 15 s

<img src="final.png" width="512" alt="no cloud folder, no cloud strip: the final screen">
