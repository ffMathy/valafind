# NarrowResults · a kind with no files shows No matching files

✅ **Holds.** After searching "pears" and clicking "Spreadsheets", the Spreadsheets chip is highlighted. The list shows "No matching files" and the heading row reads "0 results · 6 ms". I created no spreadsheet; the empty result is the only evidence that none is indexed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a kind with no files shows No matching files
Given no spreadsheet is indexed
When the user searches for anything and clicks "Spreadsheets"
Then the list shows "No matching files", and the heading row reads "0 results · … ms"
```

**Test data**

- typed “pears” into “Search files by meaning”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “pears” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “pears” into “Search files by meaning”">

**The screen it ended on**, after: click “Spreadsheets”

<img src="final.png" width="512" alt="a kind with no files shows No matching files: the final screen">
