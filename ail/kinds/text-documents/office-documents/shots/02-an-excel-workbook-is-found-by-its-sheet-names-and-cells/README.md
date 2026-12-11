# OfficeDocuments · an Excel workbook is found by its sheet names and cells

✅ **Holds.** Searching "what the telescope repairs cost" lists telescope-budget.xlsx (~/Documents, match 0.83) with the passage "Telescope budget Mirror grinding K7Q2 Observatory telescope repairs cost 900 kroner". The same passage is under "Why it matched" in the preview pane.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an Excel workbook is found by its sheet names and cells
Given a workbook with a sheet "Telescope budget" whose cells say "Mirror grinding <code>" and "Observatory
telescope repairs cost 900 kroner"
When the user searches for "what the telescope repairs cost"
Then the workbook is listed with its passage
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/telescope-budget.xlsx” into “Path in the home folder”
- typed “Telescope budget|Mirror grinding K7Q2|O…” into “Paragraphs, separated by |”
- typed “what the telescope repairs cost” into “Search files by meaning”
- ~/Documents/telescope-budget.xlsx, made with the Make a document tool from the paragraphs "Telescope budget", "Mirror grinding K7Q2" and "Observatory telescope repairs cost 900 kroner" (the tool doesn't say whether the first became the sheet name)

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/telescope-budget.xlsx” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/telescope-budget.xlsx” into “Path in the home folder”">

4. before: type “Telescope budget|Mirror grinding K7Q2|O…” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Telescope budget|Mirror grinding K7Q2|O…” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “what the telescope repairs cost” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “what the telescope repairs cost” into “Search files by meaning”">

7. before: wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 3 s">

8. 👁 watched, 1.5 s after wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.5 s after wait 3 s">

9. 👁 watched, 3.1 s after wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 3.1 s after wait 3 s">

10. 👁 watched, 4.6 s after wait 3 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 4.6 s after wait 3 s">

11. 👁 watched, 6 s after wait 3 s<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 6 s after wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="an Excel workbook is found by its sheet names and cells: the final screen">
