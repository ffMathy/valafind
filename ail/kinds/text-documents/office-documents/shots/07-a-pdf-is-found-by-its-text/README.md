# OfficeDocuments · a PDF is found by its text

✅ **Holds.** After searching for "fixing a punctured bike wheel", the launcher lists "Workshop QZ7413.pdf" (~/Documents, match 0.74) with its passage "Workshop QZ7413 How to change a flat bicycle tyre.", the sentence highlighted in the row and under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a PDF is found by its text
Given a PDF "Workshop <code>" that says "How to change a flat bicycle tyre."
When the user searches for "fixing a punctured bike wheel"
Then the PDF is listed with its passage
```

**Test data**

- chose “Make a document or a zip archive” in “Tool to run”
- typed “pdf” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/Workshop QZ7413.pdf” into “Path in the home folder”
- typed “Workshop QZ7413|How to change a flat bi…” into “Paragraphs, separated by |”
- typed “fixing a punctured bike wheel” into “Search files by meaning”
- a PDF ~/Documents/Workshop QZ7413.pdf with the paragraphs "Workshop QZ7413" and "How to change a flat bicycle tyre." (QZ7413 is the scenario's &lt;code&gt;)

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: type “pdf” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “pdf” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/Workshop QZ7413.pdf” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/Workshop QZ7413.pdf” into “Path in the home folder”">

5. after: type “Workshop QZ7413|How to change a flat bi…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Workshop QZ7413|How to change a flat bi…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

**The screen it ended on**, after: type “fixing a punctured bike wheel” into “Search files by meaning”

<img src="final.png" width="512" alt="a PDF is found by its text: the final screen">
