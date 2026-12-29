# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While indexing runs (panel: "Phase 2 · Home folder, 5 of 7 · indexing, 71%"), searching "notes" showed a yellow notice right under the header reading "Indexing isn’t finished yet, so results may be incomplete · 71% of your files are searchable", matching the panel's share. With the Slides chip chosen, the same notice shows above "No matching files". Before anything was typed, the hint showed without the notice while indexing was running.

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
- typed “600” into “How many, such as 200”
- typed “notes” into “Search files by meaning”
- 600 text notes saved in ~/Notes, so that indexing was running with some files searchable
- a search for "notes", then the Slides kind chip, which none of the files has

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “600” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “600” into “How many, such as 200”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. 👁 watched, 0.6 s after type “notes” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after type “notes” into “Search files by meaning”">

13. 👁 watched, 1.1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after type “notes” into “Search files by meaning”">

14. 👁 watched, 1.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after type “notes” into “Search files by meaning”">

15. 👁 watched, 2 s after type “notes” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after type “notes” into “Search files by meaning”">

16. 👁 watched, 2.6 s after type “notes” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.6 s after type “notes” into “Search files by meaning”">

17. 👁 watched, 3.1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.1 s after type “notes” into “Search files by meaning”">

18. after: type “notes” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “notes” into “Search files by meaning”">

19. 👁 watched, 0.5 s after click “Slides”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after click “Slides”">

20. 👁 watched, 1.1 s after click “Slides”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after click “Slides”">

21. 👁 watched, 1.6 s after click “Slides”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after click “Slides”">

22. 👁 watched, 2 s after click “Slides”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after click “Slides”">

23. 👁 watched, 2.5 s after click “Slides”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.5 s after click “Slides”">

24. 👁 watched, 3 s after click “Slides”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after click “Slides”">

**The screen it ended on**, after: click “Slides”

<img src="final.png" width="512" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
