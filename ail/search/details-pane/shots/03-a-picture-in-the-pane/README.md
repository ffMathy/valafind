# DetailsPane · a picture in the pane

✅ **Holds.** red_circle.png is the chosen (highlighted) result. The pane shows its icon, name, "~/Pictures", "PNG · 7.3 KB · Modified Today 13:41" and "Match" with 0.81. Below that, the picture fills the space down to the buttons, with no "Why it matched" or "Preview" headings. "Open", "Show in Files" and "Copy Path" are at the bottom.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture in the pane
Given a picture is the chosen result
Then the pane shows the picture as large as fits, in place of "Why it matched" and "Preview"
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “red circle” into “Search files by meaning”
- a picture ~/Pictures/red_circle.png showing a red circle, saved with the desktop tool and indexed (footer "Up to date")

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a red circle” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: type “red circle” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “red circle” into “Search files by meaning”">

**The screen it ended on**, after: click “Images”

<img src="final.png" width="512" alt="a picture in the pane: the final screen">
