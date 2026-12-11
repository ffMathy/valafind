# LauncherLayout · while indexing, the index panel takes the place of "Up to date"

✅ **Holds.** While the 300 new notes are indexed, the "Index" panel ("Indexing in the background", Phase 2 · Home folder 66%, the Documents/Pictures/Audio/Video stages) shows between the hint card and the kind chips. The footer's left side is empty and has no "Up to date"; only the key hints remain on the right.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while indexing, the index panel takes the place of "Up to date"
Given files are being indexed
Then the index panel shows between the list and the chips, and the footer has no "Up to date"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “300” into “How many, such as 200”
- 300 text notes saved in ~/Notes with the desktop tool, to start indexing

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “300” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “300” into “How many, such as 200”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

11. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.5 s after click “Run tool”">

12. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4 s after click “Run tool”">

13. 👁 watched, 4.5 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 4.5 s after click “Run tool”">

14. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 5 s after click “Run tool”">

15. 👁 watched, 5.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 5.5 s after click “Run tool”">

16. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 6 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="while indexing, the index panel takes the place of &quot;Up to date&quot;: the final screen">
