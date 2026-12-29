# Pacing · the meters mark the targets of the default limits

✅ **Holds.** With Settings at Maximum CPU 30% and Maximum disk busy 25%, and the index panel showing "Indexing in the background" after new files were saved, pointing at the CPU meter showed the tooltip "Target 27%", and pointing at the Disk meter shows the tooltip "Target 22%".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the meters mark the targets of the default limits
Given the limits in Settings are 30 % processor and 25 % disk busy, as they start
And the user saved new files, so indexing is under way and the launcher shows the index panel
When the user points at the CPU meter
Then a tooltip reads "Target 27%"
When the user points at the Disk meter
Then a tooltip reads "Target 22%"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “PacingNotes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- 300 new text notes saved in ~/PacingNotes, so that indexing was under way

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: click “Cancel”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Cancel”">

5. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save many text files” in “Tool to run”">

6. after: type “PacingNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “PacingNotes” into “Folder in the home folder, such as Notes”">

7. after: type “300” into “How many, such as 200”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “300” into “How many, such as 200”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. 👁 watched, 0.6 s after hover over “CPU”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.6 s after hover over “CPU”">

11. 👁 watched, 1 s after hover over “CPU”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after hover over “CPU”">

12. 👁 watched, 1.5 s after hover over “CPU”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after hover over “CPU”">

13. 👁 watched, 2.1 s after hover over “CPU”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after hover over “CPU”">

14. after: hover over “CPU”<br>
   <img src="step-14.png" width="512" alt="step 14: after: hover over “CPU”">

15. 👁 watched, 0.5 s after hover over “Disk”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after hover over “Disk”">

16. 👁 watched, 1 s after hover over “Disk”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after hover over “Disk”">

17. 👁 watched, 1.5 s after hover over “Disk”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after hover over “Disk”">

18. 👁 watched, 2 s after hover over “Disk”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after hover over “Disk”">

19. 👁 watched, 2.5 s after hover over “Disk”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after hover over “Disk”">

**The screen it ended on**, after: hover over “Disk”

<img src="final.png" width="512" alt="the meters mark the targets of the default limits: the final screen">
