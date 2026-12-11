# ResultRow · a picture's row

✅ **Holds.** The row for the picture red_barn.png shows a small copy of the picture (the red circle) in its rounded square where a kind's icon would be. Under it are only "red_barn.png" and "~/Pictures · Today 06:30", with no excerpt line. The accessibility tree does list an empty "HighlightedTextBlock" paragraph there, but it shows no text.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture's row
Given a picture among the results
Then its row shows a small cropped copy of the picture in place of the icon, and no excerpt
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/red_barn.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “red circle” into “Search files by meaning”
- a picture ~/Pictures/red_barn.png showing a red circle, saved with the desktop tool and found by searching "red circle"

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/red_barn.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/red_barn.png” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “a red circle” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “a red circle” into “Search files by meaning”">

6. before: wait 5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 5 s">

7. before: wait 1 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1 s">

8. 👁 watched, 3 s after wait 1 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 3 s after wait 1 s">

9. 👁 watched, 6 s after wait 1 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 6 s after wait 1 s">

10. 👁 watched, 9 s after wait 1 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 9 s after wait 1 s">

11. before: click “Images”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Images”">

**The screen it ended on**

<img src="final.png" width="480" alt="a picture's row: the final screen">
