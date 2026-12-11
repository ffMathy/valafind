# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While 600 new notes were being indexed, searching "notes about the garden" brought a yellow notice right under the header: "Indexing isn’t finished yet, so results may be incomplete · 60% of your files are searchable". The share was the one searchable at that moment. With the Spreadsheets chip chosen (none of the files are spreadsheets), the same notice showed above "No matching files". After clearing the question, the hint "Search your files by meaning" shows under "Best matches by meaning" with no yellow notice. Indexing is still running at that point: the panel reads "Indexing in the background", Phase 2 at 4 of 6.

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
- typed “notes about the garden” into “Search files by meaning”
- 600 text notes saved in ~/Notes through the desktop tools, so indexing runs
- the question "notes about the garden", then the Spreadsheets chip for "No matching files"

**Steps** (17)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “600” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “600” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. before: type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “notes about the garden” into “Search files by meaning”">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: click “Spreadsheets”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Spreadsheets”">

11. before: click “Spreadsheets”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Spreadsheets”">

12. before: type “” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “” into “Search files by meaning”">

13. 👁 watched, 0.5 s after type “” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 0.5 s after type “” into “Search files by meaning”">

14. 👁 watched, 1 s after type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1 s after type “” into “Search files by meaning”">

15. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, press Control+a on “Search files by meaning”">

16. before: press Backspace on “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: press Backspace on “Search files by meaning”">

17. before: wait 0.8 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 0.8 s">

**The screen it ended on**

<img src="final.png" width="480" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
