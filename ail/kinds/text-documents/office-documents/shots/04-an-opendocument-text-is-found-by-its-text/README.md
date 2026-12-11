# OfficeDocuments · an OpenDocument text is found by its text

✅ **Holds.** Searching "baking bread" lists "Recipe K7Q2.odt" (~/Documents, match 0.70) as 1 result, with the passage "Sourdough bread with a long cold fermentation." in the list and under "Why it matched".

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
- typed “Documents/Recipe K7Q2.odt” into “Path in the home folder”
- typed “Sourdough bread with a long cold fermen…” into “Paragraphs, separated by |”
- typed “baking bread” into “Search files by meaning”
- an OpenDocument text ~/Documents/Recipe K7Q2.odt saying "Sourdough bread with a long cold fermentation." (code K7Q2)

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “odt” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “odt” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/Recipe K7Q2.odt” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/Recipe K7Q2.odt” into “Path in the home folder”">

4. before: type “Sourdough bread with a long cold fermen…” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Sourdough bread with a long cold fermen…” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “baking bread” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “baking bread” into “Search files by meaning”">

7. before: wait 2 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="an OpenDocument text is found by its text: the final screen">
