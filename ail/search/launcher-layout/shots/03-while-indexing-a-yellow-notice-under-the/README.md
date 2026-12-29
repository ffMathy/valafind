# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While indexing was running (panel: 18 of 20, 90%), searching "notes" showed a yellow notice right under the header reading "Indexing isn’t finished yet, so results may be incomplete · 90% of your files are searchable", matching the share in the index panel. With the Slides chip chosen, the same notice shows above "No matching files". Before anything was typed, the hint showed while indexing without the notice.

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
- typed “400” into “How many, such as 200”
- typed “notes” into “Search files by meaning”
- 400 text notes saved in ~/Notes with the desktop tool "Save many text files", so that indexing was running
- a search for "notes", then the kind chip "Slides", which none of the files has

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “400” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “400” into “How many, such as 200”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Run tool”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. 👁 watched, 0.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after type “notes” into “Search files by meaning”">

11. 👁 watched, 1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “notes” into “Search files by meaning”">

12. 👁 watched, 1.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.5 s after type “notes” into “Search files by meaning”">

13. 👁 watched, 2 s after type “notes” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after type “notes” into “Search files by meaning”">

14. 👁 watched, 2.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.5 s after type “notes” into “Search files by meaning”">

15. 👁 watched, 3 s after type “notes” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after type “notes” into “Search files by meaning”">

16. after: type “notes” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “notes” into “Search files by meaning”">

17. 👁 watched, 0.5 s after click “Slides”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Slides”">

18. 👁 watched, 1 s after click “Slides”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Slides”">

19. 👁 watched, 1.5 s after click “Slides”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after click “Slides”">

20. 👁 watched, 2 s after click “Slides”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Slides”">

21. 👁 watched, 2.5 s after click “Slides”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after click “Slides”">

22. 👁 watched, 3 s after click “Slides”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after click “Slides”">

**The screen it ended on**, after: click “Slides”

<img src="final.png" width="512" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
