# OfficeDocuments · an OpenDocument text is found by its text

✅ **Holds.** After searching "baking bread", the launcher lists "Recipe K7Q4.odt" (~/Documents, match 0.70) with the passage "Sourdough bread with a long cold fermentation.". The same passage appears under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an OpenDocument text is found by its text
Given an OpenDocument text "Recipe <code>" that says "Sourdough bread with a long cold fermentation."
When the user searches for "baking bread"
Then the document is listed with its passage
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “odt” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/Recipe K7Q4.odt” into “Path in the home folder”
- typed “Sourdough bread with a long cold fermen…” into “Paragraphs, separated by |”
- typed “baking bread” into “Search files by meaning”
- an OpenDocument text ~/Documents/Recipe K7Q4.odt with the paragraph "Sourdough bread with a long cold fermentation."

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document” in “Tool to run”">

3. after: type “odt” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “odt” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/Recipe K7Q4.odt” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/Recipe K7Q4.odt” into “Path in the home folder”">

5. after: type “Sourdough bread with a long cold fermen…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Sourdough bread with a long cold fermen…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. 👁 watched, 1.1 s after type “baking bread” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after type “baking bread” into “Search files by meaning”">

8. 👁 watched, 2.1 s after type “baking bread” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after type “baking bread” into “Search files by meaning”">

9. 👁 watched, 3.1 s after type “baking bread” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after type “baking bread” into “Search files by meaning”">

10. 👁 watched, wait 1 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 1 s">

**The screen it ended on**, after: type “baking bread” into “Search files by meaning”

<img src="final.png" width="512" alt="an OpenDocument text is found by its text: the final screen">
