# NameOnly · an archive is found by its name, not by what is in it

✅ **Holds.** Searching "holiday photos from Crete" lists "holiday-photos-from-crete-7Q4K.zip" (~/Documents, 0.82) with an archive icon. Neither the result row nor the preview shows an excerpt or the other code "93XB-ZEBRA". It appears only in the desktop tools field outside the app. The preview shows only "ZIP · 162 B · Modified Today 12:38" and the match bar.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an archive is found by its name, not by what is in it
Given an archive "holiday-photos-from-crete-<code>.zip" holding a text file that says "The submarine sonar heard a
whale song <other code>."
When the user searches for "holiday photos from Crete"
Then the archive is listed
And the other code is not shown anywhere
```

**Test data**

- chose “Make a document or a zip archive” in “Tool to run”
- typed “zip” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/holiday-photos-from-crete-7Q4…” into “Path in the home folder”
- typed “The submarine sonar heard a whale song …” into “Paragraphs, separated by |”
- typed “holiday photos from Crete” into “Search files by meaning”
- a zip archive ~/Documents/holiday-photos-from-crete-7Q4K.zip holding a text file that says "The submarine sonar heard a whale song 93XB-ZEBRA."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: type “zip” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “zip” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

4. after: type “Documents/holiday-photos-from-crete-7Q4…” into “Path in the home folder”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/holiday-photos-from-crete-7Q4…” into “Path in the home folder”">

5. after: type “The submarine sonar heard a whale song …” into “Paragraphs, separated by |”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The submarine sonar heard a whale song …” into “Paragraphs, separated by |”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “holiday photos from Crete” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “holiday photos from Crete” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="an archive is found by its name, not by what is in it: the final screen">
