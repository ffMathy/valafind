# OfficeDocuments · a PowerPoint presentation is found by its slides and speaker notes

✅ **Holds.** Searching "volcano field trip" lists "Volcano ZQ7341.pptx" (~/Documents, match 0.70). Its passage and "Why it matched" read "Quarterly review Agenda Remind everyone ZQ7341 to bring ash masks for the volcano field trip": the slide text in order, ending in the speaker notes with the code. Reading the file shows the notes are a real speaker-notes part (ppt/notesSlides/notesSlide1.xml), not a third slide.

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
- typed “Documents/Volcano ZQ7341.pptx” into “Path in the home folder”
- typed “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”
- typed “volcano field trip” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/Volcano ZQ7341.pptx” into “Path in the home folder, such as .confi…”
- a PowerPoint file ~/Documents/Volcano ZQ7341.pptx with slides "Quarterly review" and "Agenda" and the speaker notes "Remind everyone ZQ7341 to bring ash masks for the volcano field trip"

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document” in “Tool to run”">

3. after: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/Volcano ZQ7341.pptx” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/Volcano ZQ7341.pptx” into “Path in the home folder”">

5. after: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. 👁 watched, 1.6 s after type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after type “volcano field trip” into “Search files by meaning”">

9. 👁 watched, 3.1 s after type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after type “volcano field trip” into “Search files by meaning”">

10. 👁 watched, 4.6 s after type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4.6 s after type “volcano field trip” into “Search files by meaning”">

11. 👁 watched, 6.1 s after type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 6.1 s after type “volcano field trip” into “Search files by meaning”">

12. after: type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “volcano field trip” into “Search files by meaning”">

13. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Show a file of the home folder” in “Tool to run”">

14. after: type “Documents/Volcano ZQ7341.pptx” into “Path in the home folder, such as .confi…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Documents/Volcano ZQ7341.pptx” into “Path in the home folder, such as .confi…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a PowerPoint presentation is found by its slides and speaker notes: the final screen">
