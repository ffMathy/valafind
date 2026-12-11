# Pacing · the meters mark the targets of the default limits

✅ **Holds.** Settings showed the starting limits of 30 % CPU and 25 % disk. After saving 300 notes, the launcher showed the index panel indexing in the background. Pointing at the CPU meter showed the tooltip "Target 27%". Pointing at the Disk meter shows the tooltip "Target 22%".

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
- typed “Pacing” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 300 new text notes saved in the home folder's "Pacing" folder to start indexing

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Cancel”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Cancel”">

4. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save many text files” in “Tool to run”">

5. after: type “Pacing” into “Folder in the home folder, such as Notes”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Pacing” into “Folder in the home folder, such as Notes”">

6. after: type “300” into “How many, such as 200”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “300” into “How many, such as 200”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

9. after: click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tap”">

10. after: hover over “CPU”<br>
   <img src="step-10.png" width="512" alt="step 10: after: hover over “CPU”">

11. after: hover over “Disk”<br>
   <img src="step-11.png" width="512" alt="step 11: after: hover over “Disk”">

12. 👁 watched, 0.6 s after hover over “Disk”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after hover over “Disk”">

13. 👁 watched, 1.1 s after hover over “Disk”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after hover over “Disk”">

14. 👁 watched, 1.6 s after hover over “Disk”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after hover over “Disk”">

**The screen it ended on**, after: hover over “Disk”

<img src="final.png" width="512" alt="the meters mark the targets of the default limits: the final screen">
