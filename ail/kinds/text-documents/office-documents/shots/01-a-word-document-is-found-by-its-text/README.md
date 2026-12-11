# OfficeDocuments · a Word document is found by its text

✅ **Holds.** Searching "collecting honey from bees" lists 1 result, "Beekeeping log K7Q2.docx" (~/Documents, 0.72), with the passage "Beekeeping log K7Q2 The beekeeper harvested honey from twelve hives this autumn.", code K7Q2 included; "Why it matched" shows the same passage.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a Word document is found by its text
Given a Word document "Beekeeping log <code>" that says "The beekeeper harvested honey from twelve hives this autumn."
When the user searches for "collecting honey from bees"
Then the document is listed with its passage, code included
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “docx” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/Beekeeping log K7Q2.docx” into “Path in the home folder”
- typed “Beekeeping log K7Q2|The beekeeper harve…” into “Paragraphs, separated by |”
- typed “collecting honey from bees” into “Search files by meaning”
- a Word document ~/Documents/Beekeeping log K7Q2.docx with the paragraphs "Beekeeping log K7Q2" and "The beekeeper harvested honey from twelve hives this autumn."

**Steps** (9)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “docx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “docx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/Beekeeping log K7Q2.docx” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/Beekeeping log K7Q2.docx” into “Path in the home folder”">

4. before: type “Beekeeping log K7Q2|The beekeeper harve…” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Beekeeping log K7Q2|The beekeeper harve…” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “collecting honey from bees” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “collecting honey from bees” into “Search files by meaning”">

7. 👁 watched, 1 s after type “collecting honey from bees” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1 s after type “collecting honey from bees” into “Search files by meaning”">

8. 👁 watched, 2.1 s after type “collecting honey from bees” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2.1 s after type “collecting honey from bees” into “Search files by meaning”">

9. 👁 watched, 3 s after type “collecting honey from bees” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 3 s after type “collecting honey from bees” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a Word document is found by its text: the final screen">
