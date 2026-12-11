# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While indexing ran, three things held. First, with results shown, a yellow notice right under the header reads "Indexing isn’t finished yet, so results may be incomplete · 90% of your files are searchable", and the index panel shows 90% at that moment. Second, after choosing the "Slides" chip (no files of that kind), the same notice appeared above "No matching files", at 71% then. Third, with the box emptied, the hint showed no notice while the panel still said indexing.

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
- typed “300” into “How many, such as 200”
- typed “notes about the garden” into “Search files by meaning”
- 300 text notes saved in ~/Notes with the desktop tool, to make the app index them

**Steps** (22)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “300” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “300” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, type “notes about the garden” into “Search files by meaning”">

8. 👁 watched, 0.5 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 0.5 s after type “notes about the garden” into “Search files by meaning”">

9. 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”">

10. 👁 watched, 1.5 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.5 s after type “notes about the garden” into “Search files by meaning”">

11. 👁 watched, wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, wait 2 s">

12. before: click “Slides”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Slides”">

13. before: click “Slides”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Slides”">

14. before: type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “” into “Search files by meaning”">

15. before: press Control+a on “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: before: press Control+a on “Search files by meaning”">

16. before: press Backspace on “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: press Backspace on “Search files by meaning”">

17. before: click “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Search files by meaning”">

18. before: click “All”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “All”">

19. before: type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “notes about the garden” into “Search files by meaning”">

20. 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”">

21. 👁 watched, 2 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 2 s after type “notes about the garden” into “Search files by meaning”">

22. 👁 watched, wait 3 s<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
