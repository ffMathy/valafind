# PhaseTabs · the phase under way is the open tab

✅ **Holds.** The launcher was opened with nothing typed after saving 300 notes. Its index panel shows the Phase 1 tab "Phase 1 · Frequently used" with a green check and "0 of 0 · done". The open tab is "Phase 2 · Home folder" with a blue "Now" pill, "77%" and the caption "7 of 9 · indexing". The line above the four stages reads "Everything else, in the same order." The screen stayed this way over 3 s of watching. Phase 2's total reads 9 rather than counting all 300 notes; the scenario only gives its numbers as an example, so I did not judge them.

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
- 300 new text notes saved in ~/Notes with the desktop tool "Save many text files"

**Steps** (19)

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

6. 👁 watched, 0.6 s after click “Index status and preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after click “Index status and preferences”">

7. 👁 watched, 1.1 s after click “Index status and preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Index status and preferences”">

8. 👁 watched, 1.6 s after click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Index status and preferences”">

9. 👁 watched, 2.1 s after click “Index status and preferences”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Index status and preferences”">

10. 👁 watched, 2.6 s after click “Index status and preferences”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.6 s after click “Index status and preferences”">

11. 👁 watched, 3.1 s after click “Index status and preferences”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.1 s after click “Index status and preferences”">

12. 👁 watched, 3.6 s after click “Index status and preferences”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.6 s after click “Index status and preferences”">

13. 👁 watched, click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, click “Tray icon”">

14. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Tray icon”">

15. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tray icon”">

16. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Tray icon”">

17. 👁 watched, 2.1 s after click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after click “Tray icon”">

18. 👁 watched, 2.6 s after click “Tray icon”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.6 s after click “Tray icon”">

19. 👁 watched, 3 s after click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3 s after click “Tray icon”">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="the phase under way is the open tab: the final screen">
