# Pictures · a TIFF picture is found by its name only, except on a Mac

✅ **Holds.** Searching "lighthouse" listed lighthouse-k7q2.tiff. Searching "a red circle" now lists qz81.png (0.76) above lighthouse-k7q2.tiff (0.61); the screen and the accessibility tree agree on that order. The TIFF shows the picture icon, as a file found by its name only on Linux.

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
- typed “Pictures/lighthouse-k7q2.tiff” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/qz81.png” into “Path in the home folder, such as Pictur…”
- typed “lighthouse” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- ~/Pictures/lighthouse-k7q2.tiff: a picture of a red circle saved as TIFF
- ~/Pictures/qz81.png: the same red circle saved as PNG

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/lighthouse-k7q2.tiff” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/lighthouse-k7q2.tiff” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/qz81.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/qz81.png” into “Path in the home folder, such as Pictur…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “a red circle” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a TIFF picture is found by its name only, except on a Mac: the final screen">
