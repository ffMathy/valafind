# LauncherLayout · while indexing, the index panel takes the place of "Up to date"

✅ **Holds.** While indexing ("Indexing in the background", Phase 2 "1 of 3 · indexing", Documents "Indexing now"), the Index panel sits between the list card and the chips row. The footer shows only "↑↓ navigate ↵ open Ctrl+↵ show in Files Tab preview", with no "Up to date". Before the run, the footer did read "✓ Up to date".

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
- 200 text notes saved in ~/Notes with the desktop tool, so the index started indexing them

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “200” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “200” into “How many, such as 200”">

5. 👁 watched, 0.8 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.8 s after click “Run tool”">

6. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.5 s after click “Run tool”">

7. 👁 watched, 2.3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.3 s after click “Run tool”">

8. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after click “Run tool”">

9. 👁 watched, 3.8 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.8 s after click “Run tool”">

10. 👁 watched, 4.6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4.6 s after click “Run tool”">

11. 👁 watched, 5.4 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 5.4 s after click “Run tool”">

12. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 6.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="while indexing, the index panel takes the place of &quot;Up to date&quot;: the final screen">
