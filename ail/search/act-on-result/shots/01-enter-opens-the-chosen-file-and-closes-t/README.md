# ActOnResult · Enter opens the chosen file and closes the launcher

✅ **Holds.** With the second result (note-5.txt) chosen and shown in the details pane, pressing Enter in the search box closed the launcher: the screen shows only the desktop and panel, and the Valafind window is gone. The desktop tools report "Opened by the app: …/home/Notes/note-5.txt", so the second result's file was handed to the system's default opener.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter opens the chosen file and closes the launcher
Given the user searched and the second result is chosen
When the user presses Enter
Then the second result's file is opened with the system's default app, and the launcher closes
```

**Test data**

- chose “List the home folder” in “Tool to run”
- typed “notes” into “Search files by meaning”
- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “5” into “How many, such as 200”
- typed “note” into “Search files by meaning”
- 5 text notes saved in ~/Notes (note-1.txt … note-5.txt) with the Save many text files tool
- searched "note"; the second result was note-5.txt

**Steps** (31)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “notes” into “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “notes” into “Search files by meaning”">

5. after: wait 2 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 2 s">

6. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Save many text files” in “Tool to run”">

7. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Notes” into “Folder in the home folder, such as Notes”">

8. after: type “5” into “How many, such as 200”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “5” into “How many, such as 200”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

12. after: wait 10 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 10 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: wait 20 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 20 s">

15. after: wait 30 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 30 s">

16. after: wait 30 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 30 s">

17. after: type “note” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “note” into “Search files by meaning”">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

19. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press ArrowDown on “Search files by meaning”">

20. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: press ArrowDown on “Search files by meaning”">

21. 👁 watched, 1.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after press Enter on “Search files by meaning”">

22. 👁 watched, 2.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after press Enter on “Search files by meaning”">

23. 👁 watched, 3.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after press Enter on “Search files by meaning”">

24. 👁 watched, click “Tray icon”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, click “Tray icon”">

25. after: press Enter on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press Enter on “Search files by meaning”">

26. after: wait 1.5 s<br>
   <img src="step-26.png" width="512" alt="step 26: after: wait 1.5 s">

27. after: click “note-5.txt”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “note-5.txt”">

28. 👁 watched, 0.8 s after press Enter on “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.8 s after press Enter on “Search files by meaning”">

29. 👁 watched, 1.6 s after press Enter on “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.6 s after press Enter on “Search files by meaning”">

30. 👁 watched, 2.3 s after press Enter on “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.3 s after press Enter on “Search files by meaning”">

31. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter opens the chosen file and closes the launcher: the final screen">
