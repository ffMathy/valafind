# NameOnly · an old Word file is found by its name only

✅ **Holds.** Searching "board meeting minutes" lists "minutes-of-the-board-meeting-K7Q2.doc" (1 result, match 0.78). Neither its row nor the preview pane shows an excerpt, and the other code ZX94W is nowhere in the Valafind window; it is only in the desktop tools' Contents box, outside the app, where it was typed to make the file.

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

- typed “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”
- typed “The elephant parade ZX94W passed the ca…” into “Contents”
- typed “board meeting minutes” into “Search files by meaning”
- a file ~/Documents/minutes-of-the-board-meeting-K7Q2.doc holding the text "The elephant parade ZX94W passed the castle gates."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”">

3. after: type “The elephant parade ZX94W passed the ca…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The elephant parade ZX94W passed the ca…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 4 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 4 s">

6. after: type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “board meeting minutes” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="an old Word file is found by its name only: the final screen">
