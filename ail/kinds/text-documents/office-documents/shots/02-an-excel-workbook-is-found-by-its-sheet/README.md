# OfficeDocuments · an Excel workbook is found by its sheet names and cells

✅ **Holds.** Searching for "what the telescope repairs cost" lists costs.xlsx (1 result, 0.83) with the passage "Telescope budget Mirror grinding &lt;code&gt; Observatory telescope repairs cost 900 kroner": the sheet name first, then both cells, with &lt;code&gt; shown literally and the repairs sentence highlighted. "Why it matched" shows the same passage. The sheet name was not readable directly in the compressed file, but the sizes of its parts fit a sheet named "Telescope budget" with exactly the two cells.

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

- chose “Make a document or a zip archive” in “Tool to run”
- typed “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/costs.xlsx” into “Path in the home folder”
- typed “Telescope budget|Mirror grinding &lt;code&gt;…” into “Paragraphs, separated by |”
- typed “what the telescope repairs cost” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/costs.xlsx” into “Path in the home folder, such as .confi…”
- a workbook ~/Documents/costs.xlsx with a sheet "Telescope budget" and the cells "Mirror grinding &lt;code&gt;" and "Observatory telescope repairs cost 900 kroner"

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: type “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “xlsx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/costs.xlsx” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/costs.xlsx” into “Path in the home folder”">

5. after: type “Telescope budget|Mirror grinding &lt;code&gt;…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Telescope budget|Mirror grinding &lt;code&gt;…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “what the telescope repairs cost” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “what the telescope repairs cost” into “Search files by meaning”">

8. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Show a file of the home folder” in “Tool to run”">

9. after: type “Documents/costs.xlsx” into “Path in the home folder, such as .confi…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/costs.xlsx” into “Path in the home folder, such as .confi…”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="an Excel workbook is found by its sheet names and cells: the final screen">
