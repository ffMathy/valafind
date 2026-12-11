# OfficeDocuments · a PowerPoint presentation is found by its slides and speaker notes

✅ **Holds.** Searching "volcano field trip" lists "Quarterly review 7Q4K.pptx" (~/Documents, 0.61). Its passage in the list and under "Why it matched" reads "Quarterly review Agenda Remind everyone 7Q4K to bring ash masks for the volcano field trip": the slide text first, ending in the speaker notes with their code 7Q4K. The file's contents shown by the desktop tool include ppt/notesSlides/notesSlide1.xml, so that text is notes, not a third slide.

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
- typed “Documents/Quarterly review 7Q4K.pptx” into “Path in the home folder”
- typed “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/Quarterly review 7Q4K.pptx” into “Path in the home folder, such as .confi…”
- typed “volcano field trip” into “Search files by meaning”
- ~/Documents/Quarterly review 7Q4K.pptx: slides "Quarterly review" and "Agenda", with the speaker notes "Remind everyone 7Q4K to bring ash masks for the volcano field trip"

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/Quarterly review 7Q4K.pptx” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/Quarterly review 7Q4K.pptx” into “Path in the home folder”">

4. before: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 1.5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1.5 s">

7. before: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="320" alt="step 7: before: choose “Show a file of the home folder” in “Tool to run”">

8. before: type “Documents/Quarterly review 7Q4K.pptx” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Documents/Quarterly review 7Q4K.pptx” into “Path in the home folder, such as .confi…”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a PowerPoint presentation is found by its slides and speaker notes: the final screen">
