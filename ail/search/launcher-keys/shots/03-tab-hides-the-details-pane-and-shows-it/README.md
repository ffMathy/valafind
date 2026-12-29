# LauncherKeys · Tab hides the details pane and shows it again

✅ **Holds.** With results and the details pane shown, the first Tab removed the pane: the rows filled the width (right edge from about x=602 to x=890) and their excerpts grew longer (tractor-manual.txt from "explains h…" to about "worn fan belt", tractor-notes.txt from "engine oil chang…" to about "ploughing seas"). The second Tab brought the pane back, showing the chosen result, tractor-manual.txt (~/Documents, Match 0.78), which is still highlighted in the list.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Tab hides the details pane and shows it again
Given results are shown with the details pane
When the user presses Tab
Then the pane is gone and the rows fill the width, their excerpts longer
When the user presses Tab again
Then the pane is back, showing the chosen result
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a long text file” in “Tool to run”
- typed “Documents/tractor-notes.txt” into “Path in the home folder, such as Docume…”
- typed “1500” into “Characters of filler before the ending,…”
- typed “The tractor needs its engine oil change…” into “The ending, a sentence”
- typed “Documents/tractor-manual.txt” into “Path in the home folder, such as Docume…”
- typed “The tractor manual explains how to chan…” into “The ending, a sentence”
- typed “tractor engine oil” into “Search files by meaning”
- ~/Documents/tractor-notes.txt: 1500 characters of filler, then a sentence about the tractor's engine oil change and hydraulic hoses
- ~/Documents/tractor-manual.txt: 1500 characters of filler, then a sentence about how to change the tractor's engine oil
- the search "tractor engine oil", which gave 2 results with tractor-manual.txt chosen

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a long text file” in “Tool to run”">

5. after: type “Documents/tractor-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/tractor-notes.txt” into “Path in the home folder, such as Docume…”">

6. after: type “1500” into “Characters of filler before the ending,…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “1500” into “Characters of filler before the ending,…”">

7. after: type “The tractor needs its engine oil change…” into “The ending, a sentence”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “The tractor needs its engine oil change…” into “The ending, a sentence”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Documents/tractor-manual.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/tractor-manual.txt” into “Path in the home folder, such as Docume…”">

10. after: type “The tractor manual explains how to chan…” into “The ending, a sentence”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “The tractor manual explains how to chan…” into “The ending, a sentence”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “tractor engine oil” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “tractor engine oil” into “Search files by meaning”">

13. after: wait 5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 5 s">

14. after: press Tab on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Tab on “Search files by meaning”">

**The screen it ended on**, after: press Tab on “Search files by meaning”

<img src="final.png" width="512" alt="Tab hides the details pane and shows it again: the final screen">
