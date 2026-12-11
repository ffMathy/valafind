# NarrowResults · a kind with no files shows No matching files

✅ **Holds.** After searching "notes about the garden" and clicking "Spreadsheets" (now the highlighted chip), the list shows "No matching files" and the heading row reads "0 results · 1 ms". No spreadsheet was indexed: I checked the home folder listing for one.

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
- typed “notes about the garden” into “Search files by meaning”

**Steps** (5)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “List the home folder” in “Tool to run”">

2. before: click “Run tool”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Run tool”">

3. before: wait 1.5 s<br>
   <img src="step-03.png" width="320" alt="step 3: before: wait 1.5 s">

4. before: click “Spreadsheets”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Spreadsheets”">

5. before: wait 1 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a kind with no files shows No matching files: the final screen">
