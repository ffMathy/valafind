# OfficeDocuments · a PowerPoint presentation is found by its slides and speaker notes

✅ **Holds.** Searching "volcano field trip" lists "Quarterly review k7q2.pptx" (~/Documents, match 0.59). Its passage in the list and under "Why it matched" reads "Quarterly review Agenda Remind everyone k7q2 to bring ash masks for the volcano field trip": the slide text first, ending in the notes with code k7q2.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a PowerPoint presentation is found by its slides and speaker notes
Given slides "Quarterly review" and "Agenda", with the notes "Remind everyone <code> to bring ash masks for the
volcano field trip"
When the user searches for "volcano field trip"
Then the presentation is listed with a passage that ends in its notes
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/Quarterly review k7q2.pptx” into “Path in the home folder”
- typed “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”
- typed “volcano field trip” into “Search files by meaning”
- a PowerPoint file ~/Documents/Quarterly review k7q2.pptx with slides "Quarterly review" and "Agenda" and the notes "Remind everyone k7q2 to bring ash masks for the volcano field trip", made with the desktop tool "Make a document" (last paragraph given as the notes)

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document” in “Tool to run”">

3. after: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/Quarterly review k7q2.pptx” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/Quarterly review k7q2.pptx” into “Path in the home folder”">

5. after: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “volcano field trip” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a PowerPoint presentation is found by its slides and speaker notes: the final screen">
