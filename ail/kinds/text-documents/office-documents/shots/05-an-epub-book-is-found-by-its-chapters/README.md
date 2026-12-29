# OfficeDocuments · an EPUB book is found by its chapters

✅ **Holds.** Searching for "pirates looking for treasure" lists book.epub (1 result, match 0.70) with its passage; "Why it matched" reads "Chapter one: the pirate ship sailed into the harbour at dawn. Chapter two &lt;code&gt;: the treasure map.", with &lt;code&gt; shown literally.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an EPUB book is found by its chapters
Given a book whose chapters say "Chapter one: the pirate ship sailed into the harbour at dawn." and "Chapter two
<code>: the treasure map."
When the user searches for "pirates looking for treasure"
Then the book is listed with its passage
```

**Test data**

- chose “Make a document or a zip archive” in “Tool to run”
- typed “epub” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/book.epub” into “Path in the home folder”
- typed “Chapter one: the pirate ship sailed int…” into “Paragraphs, separated by |”
- typed “pirates looking for treasure” into “Search files by meaning”
- an EPUB book ~/Documents/book.epub with two chapters: "Chapter one: the pirate ship sailed into the harbour at dawn." and "Chapter two &lt;code&gt;: the treasure map."

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: type “epub” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “epub” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/book.epub” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/book.epub” into “Path in the home folder”">

5. after: type “Chapter one: the pirate ship sailed int…” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Chapter one: the pirate ship sailed int…” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. 👁 watched, 1 s after type “pirates looking for treasure” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after type “pirates looking for treasure” into “Search files by meaning”">

8. 👁 watched, 2 s after type “pirates looking for treasure” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after type “pirates looking for treasure” into “Search files by meaning”">

9. 👁 watched, 3 s after type “pirates looking for treasure” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after type “pirates looking for treasure” into “Search files by meaning”">

**The screen it ended on**, after: type “pirates looking for treasure” into “Search files by meaning”

<img src="final.png" width="512" alt="an EPUB book is found by its chapters: the final screen">
