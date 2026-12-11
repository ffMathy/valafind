# Pictures · a TIFF picture is found by its name only, except on a Mac

✅ **Holds.** Searching "lighthouse" listed lighthouse-q7×2.tiff (1 result, 0.79), shown with the purple picture icon because it was found by its name only on Linux. Searching "a red circle" now lists zk81.png first (0.76, with its red-circle thumbnail) and lighthouse-q7×2.tiff below it (0.62), so the PNG is above the TIFF.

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
- typed “Pictures/zk81.png” into “Path in the home folder, such as Pictur…”
- typed “lighthouse” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- ~/Pictures/lighthouse-q7x2.tiff: a red circle saved as TIFF
- ~/Pictures/zk81.png: the same red circle saved as PNG

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/lighthouse-q7x2.tiff” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/lighthouse-q7x2.tiff” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Pictures/zk81.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/zk81.png” into “Path in the home folder, such as Pictur…”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “lighthouse” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “lighthouse” into “Search files by meaning”">

8. 👁 watched, 1.1 s after type “lighthouse” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.1 s after type “lighthouse” into “Search files by meaning”">

9. 👁 watched, 2 s after type “lighthouse” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2 s after type “lighthouse” into “Search files by meaning”">

10. 👁 watched, 3.1 s after type “lighthouse” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 3.1 s after type “lighthouse” into “Search files by meaning”">

11. before: wait 5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 5 s">

12. before: type “a red circle” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “a red circle” into “Search files by meaning”">

13. 👁 watched, 1.1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.1 s after type “a red circle” into “Search files by meaning”">

14. 👁 watched, 2.1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 2.1 s after type “a red circle” into “Search files by meaning”">

15. 👁 watched, 3 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 3 s after type “a red circle” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a TIFF picture is found by its name only, except on a Mac: the final screen">
