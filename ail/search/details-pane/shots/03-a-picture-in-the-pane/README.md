# DetailsPane · a picture in the pane

✅ **Holds.** red-circle.png is the chosen (highlighted) result, and the pane shows the picture large under the Match row, centred. Its white background blends into the card, but the circle's proportions against the thumbnail are consistent with a 4:3 picture spanning the pane's full inner width, so as large as fits. Neither "Why it matched" nor "Preview" appears in the pane, on the screen or in the accessibility tree.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture in the pane
Given a picture is the chosen result
Then the pane shows the picture as large as fits, in place of "Why it matched" and "Preview"
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/red-circle.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “red circle” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- a picture of a red circle saved at ~/Pictures/red-circle.png, indexed (footer "Up to date") and found by searching "a red circle"

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/red-circle.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/red-circle.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “red circle” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “red circle” into “Search files by meaning”">

7. after: wait 10 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 10 s">

8. 👁 watched, 1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after type “a red circle” into “Search files by meaning”">

9. 👁 watched, 2 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after type “a red circle” into “Search files by meaning”">

10. 👁 watched, 3 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after type “a red circle” into “Search files by meaning”">

**The screen it ended on**, after: type “a red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="a picture in the pane: the final screen">
