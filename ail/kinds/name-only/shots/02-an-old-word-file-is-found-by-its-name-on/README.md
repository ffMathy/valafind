# NameOnly · an old Word file is found by its name only

✅ **Holds.** Searching for "board meeting minutes" lists "minutes-of-the-board-meeting-QX7431.doc" (1 result, match 0.79). The row and the preview pane show only its name, folder, type, size, date and match, with no excerpt, and the other code ZK9052 is not shown anywhere in Valafind.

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
- typed “The elephant parade ZK9052 passed the c…” into “Contents”
- typed “board meeting minutes” into “Search files by meaning”
- a file ~/Documents/minutes-of-the-board-meeting-QX7431.doc holding the text "The elephant parade ZK9052 passed the castle gates."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”">

3. after: type “The elephant parade ZK9052 passed the c…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The elephant parade ZK9052 passed the c…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after type “board meeting minutes” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after type “board meeting minutes” into “Search files by meaning”">

7. 👁 watched, 3 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after type “board meeting minutes” into “Search files by meaning”">

**The screen it ended on**, after: type “board meeting minutes” into “Search files by meaning”

<img src="final.png" width="512" alt="an old Word file is found by its name only: the final screen">
