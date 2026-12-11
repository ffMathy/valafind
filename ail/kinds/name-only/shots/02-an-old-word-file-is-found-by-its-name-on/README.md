# NameOnly · an old Word file is found by its name only

✅ **Holds.** Searching "board meeting minutes" lists "minutes-of-the-board-meeting-q7k4.doc" (~/Documents, match 0.78, 1 result). Its row and preview show only the name, folder, "DOC · 55 B · Modified Today 14:48" and the match bar, with no excerpt. The other code ZEBRA5821 appears nowhere in the Valafind window.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an old Word file is found by its name only
Given a file "minutes-of-the-board-meeting-<code>.doc" that holds the text "The elephant parade <other code>
passed the castle gates."
When the user searches for "board meeting minutes"
Then the file is listed
And the other code is not shown anywhere
```

**Test data**

- chose “Make a document or a zip archive” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”
- typed “The elephant parade ZEBRA5821 passed th…” into “Contents”
- typed “board meeting minutes” into “Search files by meaning”
- a file ~/Documents/minutes-of-the-board-meeting-q7k4.doc holding the text "The elephant parade ZEBRA5821 passed the castle gates."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a document or a zip archive” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”">

5. after: type “The elephant parade ZEBRA5821 passed th…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The elephant parade ZEBRA5821 passed th…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

**The screen it ended on**, after: type “board meeting minutes” into “Search files by meaning”

<img src="final.png" width="512" alt="an old Word file is found by its name only: the final screen">
