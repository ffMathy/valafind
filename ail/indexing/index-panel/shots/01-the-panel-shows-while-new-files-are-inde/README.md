# IndexPanel · the panel shows while new files are indexed

✅ **Holds.** With 300 new notes saved and the launcher opened from the tray with nothing typed, the "Index" panel shows the tabs "Phase 1 · Frequently used" (0 of 0 · done) and "Phase 2 · Home folder" (15 of 17 · indexing, Now, 88%), the state "Indexing in the background" with a green dot, and the meters CPU 66% and Disk 0.6 MB/s.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the panel shows while new files are indexed
Given Valafind was up to date and the user saved 300 new notes in the home folder
When the user opens the launcher with nothing typed
Then the "Index" panel shows the tabs "Phase 1 · Frequently used" and "Phase 2 · Home folder" with a percentage,
the state "Indexing in the background" with the CPU and Disk meters
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- 300 new text notes saved in ~/Notes with the desktop tool "Save many text files", after Valafind showed "Up to date"

**Steps** (22)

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

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5 s after click “Run tool”">

10. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6 s after click “Run tool”">

11. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 7 s after click “Run tool”">

12. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 8 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: click “Close”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Close”">

15. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Tray icon”">

16. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Tray icon”">

17. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Tray icon”">

18. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “Tray icon”">

19. 👁 watched, 2.5 s after click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “Tray icon”">

20. 👁 watched, 3.1 s after click “Tray icon”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.1 s after click “Tray icon”">

21. 👁 watched, 3.5 s after click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3.5 s after click “Tray icon”">

22. 👁 watched, 4 s after click “Tray icon”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 4 s after click “Tray icon”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="the panel shows while new files are indexed: the final screen">
