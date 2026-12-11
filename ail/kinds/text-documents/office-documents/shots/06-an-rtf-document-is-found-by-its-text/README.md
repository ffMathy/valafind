# OfficeDocuments · an RTF document is found by its text

✅ **Holds.** After searching "knitting a scarf", the list shows one result, "Pattern K7Q2.rtf" (~/Documents, match 0.76), with its passage "How to knit a wool scarf for the winter.", which also appears under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an RTF document is found by its text
Given an RTF document "Pattern <code>" that says "How to knit a wool scarf for the winter."
When the user searches for "knitting a scarf"
Then the document is listed with its passage
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/Pattern K7Q2.rtf” into “Path in the home folder”
- typed “How to knit a wool scarf for the winter.” into “Paragraphs, separated by |”
- typed “knitting a scarf” into “Search files by meaning”
- an RTF document ~/Documents/Pattern K7Q2.rtf that says "How to knit a wool scarf for the winter."

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/Pattern K7Q2.rtf” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/Pattern K7Q2.rtf” into “Path in the home folder”">

4. before: type “How to knit a wool scarf for the winter.” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “How to knit a wool scarf for the winter.” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “knitting a scarf” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “knitting a scarf” into “Search files by meaning”">

7. before: wait 2 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="an RTF document is found by its text: the final screen">
