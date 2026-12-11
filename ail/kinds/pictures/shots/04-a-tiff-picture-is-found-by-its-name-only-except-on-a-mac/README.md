# Pictures · a TIFF picture is found by its name only, except on a Mac

✅ **Holds.** Searching "lighthouse" listed lighthouse-q7x2.tiff. Once the index finished, searching "a red circle" lists x9k4m2.png first (0.76), shown with its red-circle thumbnail, above lighthouse-q7x2.tiff (0.62), which shows the purple picture icon because it was found by name only. While indexing was still running this search had briefly shown the TIFF on top.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a TIFF picture is found by its name only, except on a Mac
Given a red circle saved as TIFF under the name "lighthouse-<code>.tiff", and the same circle as a PNG
When the user searches for "lighthouse"
Then the TIFF is listed
When the user searches for "a red circle"
Then the PNG is listed above the TIFF
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/lighthouse-q7x2.tiff” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/x9k4m2.png” into “Path in the home folder, such as Pictur…”
- typed “lighthouse” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- a red circle saved as TIFF at ~/Pictures/lighthouse-q7x2.tiff
- the same red circle saved as PNG at ~/Pictures/x9k4m2.png

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/lighthouse-q7x2.tiff” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/lighthouse-q7x2.tiff” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Pictures/x9k4m2.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/x9k4m2.png” into “Path in the home folder, such as Pictur…”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 3 s">

9. before: wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 5 s">

10. before: wait 2 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 2 s">

11. before: wait 2.5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a TIFF picture is found by its name only, except on a Mac: the final screen">
