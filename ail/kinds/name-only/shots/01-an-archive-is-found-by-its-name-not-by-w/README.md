# NameOnly · an archive is found by its name, not by what is in it

✅ **Holds.** Searching "holiday photos from Crete" lists one result, "holiday-photos-from-crete-7Q4K.zip" in ~/Documents (match 0.82). The detail panel shows only the name, folder and "ZIP · 162 B · Modified Today 12:24", with no excerpt or preview. The inner code ZEBRA-9182 is not shown anywhere in the Valafind window.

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

- chose “Save an encoded or binary file” in “Tool to run”
- chose “Make a document” in “Tool to run”
- typed “zip” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/holiday-photos-from-crete-7Q4…” into “Path in the home folder”
- typed “The submarine sonar heard a whale song …” into “Paragraphs, separated by |”
- typed “holiday photos from Crete” into “Search files by meaning”
- an archive ~/Documents/holiday-photos-from-crete-7Q4K.zip holding a text file that says "The submarine sonar heard a whale song ZEBRA-9182."

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Make a document” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Make a document” in “Tool to run”">

4. after: type “zip” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “zip” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

5. after: type “Documents/holiday-photos-from-crete-7Q4…” into “Path in the home folder”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/holiday-photos-from-crete-7Q4…” into “Path in the home folder”">

6. after: type “The submarine sonar heard a whale song …” into “Paragraphs, separated by |”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “The submarine sonar heard a whale song …” into “Paragraphs, separated by |”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “holiday photos from Crete” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “holiday photos from Crete” into “Search files by meaning”">

**The screen it ended on**, after: wait 5 s

<img src="final.png" width="512" alt="an archive is found by its name, not by what is in it: the final screen">
