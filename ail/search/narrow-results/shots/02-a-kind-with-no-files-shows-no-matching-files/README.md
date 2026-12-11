# NarrowResults · a kind with no files shows No matching files

✅ **Holds.** After searching "budget numbers" and clicking "Spreadsheets", that chip is shaded as chosen. The list shows "No matching files" and the heading row reads "0 results · 1 ms", which matches "0 results · … ms". The home folder listing earlier showed no spreadsheet files, so none are indexed. The "All" search already found 0 results before the click, so this shows the empty state, not the chip filtering files out.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a kind with no files shows No matching files
Given no spreadsheet is indexed
When the user searches for anything and clicks "Spreadsheets"
Then the list shows "No matching files", and the heading row reads "0 results · … ms"
```

**Test data**

- chose “List the home folder” in “Tool to run”
- typed “budget numbers” into “Search files by meaning”
- a home folder with no spreadsheet files (checked with the home folder listing)

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: wait 1.5 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 1.5 s">

5. 👁 watched, 0.5 s after click “Spreadsheets”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Spreadsheets”">

6. 👁 watched, 1 s after click “Spreadsheets”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Spreadsheets”">

7. 👁 watched, 1.5 s after click “Spreadsheets”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Spreadsheets”">

8. 👁 watched, 2 s after click “Spreadsheets”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Spreadsheets”">

**The screen it ended on**, after: click “Spreadsheets”

<img src="final.png" width="512" alt="a kind with no files shows No matching files: the final screen">
