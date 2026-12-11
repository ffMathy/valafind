# OfficeDocuments · an Excel workbook is found by its sheet names and cells

✅ **Holds.** Searching "what the telescope repairs cost" lists Telescope.xlsx (~/Documents, match 0.83) as the only result. Its passage, "Telescope budget Mirror grinding K7Q2 Observatory telescope repairs cost 900 kroner", appears in the result row and under "Why it matched", with "Observatory telescope repairs cost 900 kroner" highlighted.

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
- typed “Documents/Telescope.xlsx” into “Path in the home folder”
- typed “Telescope budget|Mirror grinding K7Q2|O…” into “Paragraphs, separated by |”
- typed “what the telescope repairs cost” into “Search files by meaning”
- ~/Documents/Telescope.xlsx, made with the desktop tool from the paragraphs "Telescope budget", "Mirror grinding K7Q2" and "Observatory telescope repairs cost 900 kroner" (the tool's status doesn't say whether "Telescope budget" became the sheet name or a cell)

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document” in “Tool to run”">

3. after: type “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/Telescope.xlsx” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/Telescope.xlsx” into “Path in the home folder”">

5. after: type “Telescope budget|Mirror grinding K7Q2|O…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Telescope budget|Mirror grinding K7Q2|O…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “what the telescope repairs cost” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “what the telescope repairs cost” into “Search files by meaning”">

8. 👁 watched, 2.1 s after wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after wait 3 s">

9. 👁 watched, 4.1 s after wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.1 s after wait 3 s">

10. 👁 watched, 6.1 s after wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6.1 s after wait 3 s">

11. 👁 watched, 8.1 s after wait 3 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 8.1 s after wait 3 s">

12. 👁 watched, 10.1 s after wait 3 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 10.1 s after wait 3 s">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="an Excel workbook is found by its sheet names and cells: the final screen">
