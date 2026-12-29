# OfficeDocuments · an Excel workbook is found by its sheet names and cells

✅ **Holds.** Searching for "what the telescope repairs cost" lists costs.xlsx (XLSX, ~/Documents) as the 1 result, match 0.83, with the passage "Telescope budget Mirror grinding &lt;code&gt; Observatory telescope repairs cost 900 kroner". The repairs cell is highlighted, and the same passage is under "Why it matched". The preview starts with "Telescope budget", then the two cells, and shows no other sheet name. That it is the sheet's name is inferred from this order, as the file's inner structure was not opened.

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
- a workbook ~/Documents/costs.xlsx made with the desktop tool from "Telescope budget" (first entry, taken as the sheet name), "Mirror grinding &lt;code&gt;" and "Observatory telescope repairs cost 900 kroner"

**Steps** (6)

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

**The screen it ended on**, after: type “what the telescope repairs cost” into “Search files by meaning”

<img src="final.png" width="512" alt="an Excel workbook is found by its sheet names and cells: the final screen">
