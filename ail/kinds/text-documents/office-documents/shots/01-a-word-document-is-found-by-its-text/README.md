# OfficeDocuments · a Word document is found by its text

✅ **Holds.** Searching "collecting honey from bees" lists "Beekeeping log QX7-4821.docx" (1 result, match 0.74). Its passage reads "Beekeeping log QX7-4821 The beekeeper harvested honey from twelve hives this autumn.", so the code QX7-4821 is included. "Why it matched" shows the same text.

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
- typed “Documents/Beekeeping log QX7-4821.docx” into “Path in the home folder”
- typed “Beekeeping log QX7-4821|The beekeeper h…” into “Paragraphs, separated by |”
- typed “collecting honey from bees” into “Search files by meaning”
- a Word document ~/Documents/Beekeeping log QX7-4821.docx with paragraphs "Beekeeping log QX7-4821" and "The beekeeper harvested honey from twelve hives this autumn."

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document” in “Tool to run”">

3. after: type “docx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “docx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/Beekeeping log QX7-4821.docx” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/Beekeeping log QX7-4821.docx” into “Path in the home folder”">

5. after: type “Beekeeping log QX7-4821|The beekeeper h…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Beekeeping log QX7-4821|The beekeeper h…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “collecting honey from bees” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “collecting honey from bees” into “Search files by meaning”">

8. 👁 watched, 1.6 s after wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after wait 3 s">

9. 👁 watched, 3.1 s after wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after wait 3 s">

10. 👁 watched, 4.5 s after wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4.5 s after wait 3 s">

11. 👁 watched, 6.1 s after wait 3 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 6.1 s after wait 3 s">

12. 👁 watched, 7.5 s after wait 3 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 7.5 s after wait 3 s">

13. 👁 watched, 9.1 s after wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 9.1 s after wait 3 s">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a Word document is found by its text: the final screen">
