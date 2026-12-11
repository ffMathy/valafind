# Pacing · the meters mark the targets of the default limits

✅ **Holds.** Settings showed the starting limits of 30 % processor and 25 % disk busy (I cancelled without changing them). After saving 300 notes in PaceNotes, the launcher's index panel shows indexing under way ("19 of 21 · indexing"). Pointing at the CPU progress bar showed a tooltip reading "Target 27%". Pointing at the Disk progress bar now shows a tooltip reading "Target 22%".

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
- typed “PaceNotes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 text notes saved in the home folder's PaceNotes folder to start indexing

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “PaceNotes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “PaceNotes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: click “Index status and preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Index status and preferences”">

7. after: hover over “CPU”<br>
   <img src="step-07.png" width="512" alt="step 7: after: hover over “CPU”">

8. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: hover over “CPU”<br>
   <img src="step-11.png" width="512" alt="step 11: after: hover over “CPU”">

12. 👁 watched, 0.5 s after hover over “CPU”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after hover over “CPU”">

13. 👁 watched, 1 s after hover over “CPU”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after hover over “CPU”">

14. 👁 watched, 1.6 s after hover over “CPU”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after hover over “CPU”">

15. 👁 watched, 2 s after hover over “CPU”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after hover over “CPU”">

16. 👁 watched, 2.5 s after hover over “CPU”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.5 s after hover over “CPU”">

17. after: hover over “CPU”<br>
   <img src="step-17.png" width="512" alt="step 17: after: hover over “CPU”">

18. 👁 watched, 0.6 s after hover over “Disk”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 0.6 s after hover over “Disk”">

19. 👁 watched, 1 s after hover over “Disk”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after hover over “Disk”">

20. 👁 watched, 1.5 s after hover over “Disk”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.5 s after hover over “Disk”">

21. 👁 watched, 2.1 s after hover over “Disk”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.1 s after hover over “Disk”">

**The screen it ended on**, after: hover over “Disk”

<img src="final.png" width="512" alt="the meters mark the targets of the default limits: the final screen">
