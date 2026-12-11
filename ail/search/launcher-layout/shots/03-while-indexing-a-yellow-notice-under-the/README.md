# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While indexing ran, searching "notes about the garden" showed a yellow notice right under the header with the share searchable then (33%). With the Images chip it showed above "No matching files" too (75%). Now the question is cleared and the hint "Search your files by meaning" shows with no yellow notice, while the index panel still says 75% indexing.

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
- typed “notes about the garden” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- 400 text files saved in ~/Notes with the 'Save many text files' tool, so indexing was running during the search

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “400” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “400” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “notes about the garden” into “Search files by meaning”">

7. after: press Enter on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Enter on “Search files by meaning”">

8. after: click “Images”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Images”">

9. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1.5 s">

12. after: click “Images”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Images”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. after: type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “” into “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
