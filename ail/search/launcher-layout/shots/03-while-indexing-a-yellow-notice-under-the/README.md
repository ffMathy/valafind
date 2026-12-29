# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While indexing runs (panel: 8 of 10, 80%), the search "notes about the workshop" shows a yellow notice right under the header: "Indexing isn’t finished yet, so results may be incomplete · 80% of your files are searchable", matching the panel's share. With the Slides chip chosen it still shows above "No matching files". Before anything was typed, the hint showed without the notice while indexing was running.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while indexing, a yellow notice under the search box says the results may be incomplete
Given indexing is running and some of the files are searchable, such as 41%
When the user searches for anything
Then right under the header a yellow notice reads "Indexing isn’t finished yet, so results may be incomplete · 41% of your files are searchable", with the share searchable at that moment
And it shows above "No matching files" too (a kind chip that none of the files has gives it), but not with the hint before anything is asked
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “2000” into “How many, such as 200”
- typed “notes about the workshop” into “Search files by meaning”
- 2000 text notes saved in ~/Notes with the desktop tool "Save many text files", so that indexing was running
- the search "notes about the workshop", then the Slides chip, which none of the files has

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “2000” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “2000” into “How many, such as 200”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

10. 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”">

11. 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”">

12. after: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes about the workshop” into “Search files by meaning”">

13. 👁 watched, 1 s after click “Slides”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Slides”">

14. 👁 watched, 2 s after click “Slides”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Slides”">

15. 👁 watched, 3 s after click “Slides”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after click “Slides”">

**The screen it ended on**, after: click “Slides”

<img src="final.png" width="512" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
