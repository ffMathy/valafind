# PhaseTabs · the phase under way is the open tab

✅ **Holds.** With the search empty, the launcher's index panel shows the Phase 1 tab as "Phase 1 · Frequently used" with a green check and "0 of 0 · done". The open Phase 2 tab shows "Phase 2 · Home folder", a "Now" pill, "83%" and the caption "10 of 12 · indexing". The line above the stages reads "Everything else, in the same order."

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the phase under way is the open tab
Given Valafind indexes the home folder, no file was used recently, and the user saved 300 new notes in it
When the user opens the launcher with nothing typed while they are indexed, and stays on it (the tabs are in the
launcher's index panel, not in Settings)
Then the tabs read "Phase 1 · Frequently used" with a check and "0 of 0 · done", and "Phase 2 · Home folder" with
"Now", a percentage and a caption such as "16 of 26 · indexing"
And the line above the stages reads "Everything else, in the same order."
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- 300 new text notes saved in ~/Notes with the desktop tool, so Phase 2 indexes them

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, click “Index status and preferences”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Index status and preferences”">

11. 👁 watched, 0.6 s after click “Index status and preferences”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Index status and preferences”">

12. 👁 watched, 1 s after click “Index status and preferences”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Index status and preferences”">

13. 👁 watched, 1.5 s after click “Index status and preferences”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Index status and preferences”">

14. 👁 watched, 2.1 s after click “Index status and preferences”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after click “Index status and preferences”">

15. 👁 watched, 2.5 s after click “Index status and preferences”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after click “Index status and preferences”">

16. 👁 watched, click “Cancel”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, click “Cancel”">

17. 👁 watched, 0.6 s after click “Cancel”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.6 s after click “Cancel”">

18. 👁 watched, 1 s after click “Cancel”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Cancel”">

19. 👁 watched, 1.5 s after click “Cancel”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Cancel”">

20. 👁 watched, click “Tray icon”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, click “Tray icon”">

21. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “Tray icon”">

22. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “Tray icon”">

23. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “Tray icon”">

24. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after click “Tray icon”">

25. 👁 watched, 2.5 s after click “Tray icon”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.5 s after click “Tray icon”">

26. 👁 watched, 3 s after click “Tray icon”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after click “Tray icon”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the phase under way is the open tab: the final screen">
