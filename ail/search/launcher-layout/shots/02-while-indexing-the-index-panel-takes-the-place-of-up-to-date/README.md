# LauncherLayout · while indexing, the index panel takes the place of "Up to date"

✅ **Holds.** While files are being indexed, the index panel ("Index", "Indexing in the background", "Phase 2 · Home folder 1 of 3 · indexing", the Documents/Pictures/Audio/Video stages) shows between the hint card and the kind chips. The footer holds only "↑↓ navigate ↵ open Ctrl+↵ show in Files Tab preview", with no "Up to date" (it read "✓ Up to date" before indexing started).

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
- typed “200” into “How many, such as 200”
- 200 text notes saved in ~/Notes with the desktop tool, which started indexing

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “200” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “200” into “How many, such as 200”">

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

10. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 3.1 s after click “Run tool”">

11. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 3.5 s after click “Run tool”">

12. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 4.1 s after click “Run tool”">

**The screen it ended on**

<img src="final.png" width="480" alt="while indexing, the index panel takes the place of &quot;Up to date&quot;: the final screen">
