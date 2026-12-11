# Pictures · a picture is found by what it shows

✅ **Holds.** Searching "a red circle" listed qzx481.png (the red circle) at 0.76 above wvk903.png (the blue square) at 0.63. Searching "a blue square" now lists wvk903.png (blue square thumbnail) at 0.79 above qzx481.png (red circle thumbnail) at 0.68.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture is found by what it shows
Given a picture of a red circle and a picture of a blue square, with names that mean nothing
When the user searches for "a red circle"
Then the red circle is listed above the blue square
When the user searches for "a blue square"
Then the blue square is listed above the red circle
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/qzx481.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/wvk903.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “a blue square” into “Search files by meaning”
- a picture of a red circle saved as ~/Pictures/qzx481.png
- a picture of a blue square saved as ~/Pictures/wvk903.png

**Steps** (13)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/qzx481.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/qzx481.png” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Pictures/wvk903.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/wvk903.png” into “Path in the home folder, such as Pictur…”">

6. before: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “a blue square” into “What it shows: a red circle, a blue squ…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 3 s">

9. before: wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 5 s">

10. before: wait 8 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 8 s">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

12. before: type “a blue square” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “a blue square” into “Search files by meaning”">

13. before: wait 2 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a picture is found by what it shows: the final screen">
