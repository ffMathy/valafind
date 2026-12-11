# ResultRow · a picture's row

✅ **Holds.** The sunset_beach.png row shows a small copy of the saved picture (the red circle) in the 38×38 icon spot, not a kind glyph. Under the bold name there is only "~/Pictures · Today 08:28" and no excerpt line. The details pane shows the same picture larger.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture's row
Given a picture among the results
Then its row shows a small cropped copy of the picture in place of the icon, and no excerpt
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/sunset_beach.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “red circle” into “Search files by meaning”
- typed “sunset beach” into “Search files by meaning”
- a picture ~/Pictures/sunset_beach.png showing a red circle, saved with the desktop tool

**Steps** (8)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/sunset_beach.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/sunset_beach.png” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “a red circle” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “a red circle” into “Search files by meaning”">

6. before: wait 3 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 3 s">

7. before: wait 5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 5 s">

8. before: type “sunset beach” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “sunset beach” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a picture's row: the final screen">
