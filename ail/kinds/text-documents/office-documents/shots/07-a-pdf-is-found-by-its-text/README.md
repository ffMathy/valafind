# OfficeDocuments · a PDF is found by its text

✅ **Holds.** Searching "fixing a punctured bike wheel" lists "Workshop K7Q2.pdf" (~/Documents, 0.71). Its passage "How to change a flat bicycle tyre." shows in the list and under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a PDF is found by its text
Given a PDF "Workshop <code>" that says "How to change a flat bicycle tyre."
When the user searches for "fixing a punctured bike wheel"
Then the PDF is listed with its passage
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “pdf” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/Workshop K7Q2.pdf” into “Path in the home folder”
- typed “How to change a flat bicycle tyre.” into “Paragraphs, separated by |”
- typed “fixing a punctured bike wheel” into “Search files by meaning”
- a PDF ~/Documents/Workshop K7Q2.pdf that says "How to change a flat bicycle tyre.", made with the desktop tool "Make a document"

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “pdf” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “pdf” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/Workshop K7Q2.pdf” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/Workshop K7Q2.pdf” into “Path in the home folder”">

4. before: type “How to change a flat bicycle tyre.” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “How to change a flat bicycle tyre.” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “fixing a punctured bike wheel” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “fixing a punctured bike wheel” into “Search files by meaning”">

7. before: wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 3 s">

8. before: type “fixing a punctured bike wheel” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “fixing a punctured bike wheel” into “Search files by meaning”">

9. 👁 watched, 1 s after type “fixing a punctured bike wheel” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1 s after type “fixing a punctured bike wheel” into “Search files by meaning”">

10. 👁 watched, 2 s after type “fixing a punctured bike wheel” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 2 s after type “fixing a punctured bike wheel” into “Search files by meaning”">

11. 👁 watched, 3 s after type “fixing a punctured bike wheel” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 3 s after type “fixing a punctured bike wheel” into “Search files by meaning”">

12. 👁 watched, 4 s after type “fixing a punctured bike wheel” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 4 s after type “fixing a punctured bike wheel” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a PDF is found by its text: the final screen">
