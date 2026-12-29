# NarrowResults · a kind with no files shows No matching files

✅ **Holds.** After searching for "pears" and clicking "Spreadsheets", the chip is highlighted, the list shows "No matching files", and the heading row reads "0 results · 1 ms", with the index "Up to date".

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
- chose “Save a text file” in “Tool to run”
- typed “Documents/pears.txt” into “Path in the home folder, such as Docume…”
- typed “Ripe pears from the orchard are sweet a…” into “Contents”
- typed “pears” into “Search files by meaning”
- a text note ~/Documents/pears.txt reading "Ripe pears from the orchard are sweet and juicy in autumn."; no spreadsheet was made

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/pears.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Ripe pears from the orchard are sweet a…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Ripe pears from the orchard are sweet a…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “pears” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “pears” into “Search files by meaning”">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

**The screen it ended on**, after: click “Spreadsheets”

<img src="final.png" width="512" alt="a kind with no files shows No matching files: the final screen">
