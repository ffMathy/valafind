# OfficeDocuments · an RTF document is found by its text

✅ **Holds.** After searching "knitting a scarf", the launcher shows "1 result": pattern.rtf in ~/Documents, with the passage "Pattern QX7431 How to knit a wool scarf for the winter." in the list and under "Why it matched".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an RTF document is found by its text
Given an RTF document "Pattern <code>" that says "How to knit a wool scarf for the winter."
When the user searches for "knitting a scarf"
Then the document is listed with its passage
```

**Test data**

- chose “Make a document or a zip archive” in “Tool to run”
- typed “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/pattern.rtf” into “Path in the home folder”
- typed “Pattern QX7431|How to knit a wool scarf…” into “Paragraphs, separated by |”
- typed “knitting a scarf” into “Search files by meaning”
- an RTF document ~/Documents/pattern.rtf with the paragraphs "Pattern QX7431" and "How to knit a wool scarf for the winter."

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: type “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “rtf” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/pattern.rtf” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/pattern.rtf” into “Path in the home folder”">

5. after: type “Pattern QX7431|How to knit a wool scarf…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Pattern QX7431|How to knit a wool scarf…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. 👁 watched, 1 s after type “knitting a scarf” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after type “knitting a scarf” into “Search files by meaning”">

8. 👁 watched, 2 s after type “knitting a scarf” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after type “knitting a scarf” into “Search files by meaning”">

9. 👁 watched, 3 s after type “knitting a scarf” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after type “knitting a scarf” into “Search files by meaning”">

**The screen it ended on**, after: type “knitting a scarf” into “Search files by meaning”

<img src="final.png" width="512" alt="an RTF document is found by its text: the final screen">
