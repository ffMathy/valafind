# NarrowResults · a kind with no files shows No matching files

✅ **Holds.** After searching "budget for the garden" and clicking "Spreadsheets" (now highlighted), the list shows "No matching files" and the heading row reads "0 results · 3 ms".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a kind with no files shows No matching files
Given no spreadsheet is indexed
When the user searches for anything and clicks "Spreadsheets"
Then the list shows "No matching files", and the heading row reads "0 results · … ms"
```

**Test data**

- typed “budget for the garden” into “Search files by meaning”
- chose “List the home folder” in “Tool to run”

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “budget for the garden” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “budget for the garden” into “Search files by meaning”">

3. after: click “Spreadsheets”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Spreadsheets”">

4. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “List the home folder” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a kind with no files shows No matching files: the final screen">
