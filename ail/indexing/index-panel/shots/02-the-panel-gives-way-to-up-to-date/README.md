# IndexPanel · the panel gives way to "Up to date"

✅ **Holds.** After 5 new notes were saved, the "Index" panel showed "Indexing in the background" with Phase 2 counting up to 4 of 5. Once the last note was done the panel disappeared, and the footer now reads "Up to date" with a check mark.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the panel gives way to "Up to date"
Given the user saved a handful of new notes (such as 5), and the panel shows while they are indexed
When the last of them is done (a minute or two; keep the search box empty, or indexing holds back)
Then the panel is gone and the footer reads "Up to date"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “5” into “How many, such as 200”
- 5 new text notes saved in ~/Notes with the desktop tool "Save many text files"

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “5” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “5” into “How many, such as 200”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Run tool”">

9. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5 s after click “Run tool”">

10. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6 s after click “Run tool”">

11. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 7 s after click “Run tool”">

12. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 8.1 s after click “Run tool”">

13. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 9 s after click “Run tool”">

14. 👁 watched, 10.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 10.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the panel gives way to &quot;Up to date&quot;: the final screen">
