# OfficeDocuments · a PowerPoint presentation is found by its slides and speaker notes

✅ **Holds.** Searching for "volcano field trip" lists review.pptx (1 result, 0.60). Its passage under "Why it matched" reads "Quarterly review Agenda Remind everyone &lt;code&gt; to bring ash masks for the volcano field trip": the slide text first, ending in the notes, &lt;code&gt; included. The file holds a ppt/notesSlides/notesSlide1.xml part, so it has real speaker notes. The tool's output is cut off before the slide parts, so I did not see how the two titles are split across slides.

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

- chose “Make a document or a zip archive” in “Tool to run”
- typed “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/review.pptx” into “Path in the home folder”
- typed “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”
- typed “volcano field trip” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/review.pptx” into “Path in the home folder, such as .confi…”
- ~/Documents/review.pptx: a presentation made with the paragraphs "Quarterly review", "Agenda" and "Remind everyone &lt;code&gt; to bring ash masks for the volcano field trip", with a speaker notes part in the file

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “pptx” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/review.pptx” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/review.pptx” into “Path in the home folder”">

5. after: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Quarterly review|Agenda|Remind everyone…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “volcano field trip” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “volcano field trip” into “Search files by meaning”">

8. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Show a file of the home folder” in “Tool to run”">

9. after: type “Documents/review.pptx” into “Path in the home folder, such as .confi…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/review.pptx” into “Path in the home folder, such as .confi…”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a PowerPoint presentation is found by its slides and speaker notes: the final screen">
