# OfficeDocuments · an RTF document is found by its text

✅ **Holds.** Searching "knitting a scarf" lists "Pattern Z7K4.rtf" (1 result, match 0.77) with the passage "How to knit a wool scarf for the winter.", shown both in the list and under "Why it matched".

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
- typed “Pattern Z7K4.rtf” into “Path in the home folder”
- typed “How to knit a wool scarf for the winter.” into “Paragraphs, separated by |”
- typed “knitting a scarf” into “Search files by meaning”
- an RTF document ~/Pattern Z7K4.rtf saying "How to knit a wool scarf for the winter."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document” in “Tool to run”">

3. after: type “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Pattern Z7K4.rtf” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Pattern Z7K4.rtf” into “Path in the home folder”">

5. after: type “How to knit a wool scarf for the winter.” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “How to knit a wool scarf for the winter.” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “knitting a scarf” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “knitting a scarf” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="an RTF document is found by its text: the final screen">
