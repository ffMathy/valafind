# Pictures · a TIFF picture is found by its name only, except on a Mac

✅ **Holds.** Searching "lighthouse" listed lighthouse-7q4z.tiff (0.78, with the purple picture icon). Searching "a red circle" then listed img-83k2x.png first (0.76, with its red circle thumbnail) above lighthouse-7q4z.tiff (0.60, picture icon only), with the index "Up to date".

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
- typed “Pictures/lighthouse-7q4z.tiff” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/img-83k2x.png” into “Path in the home folder, such as Pictur…”
- typed “lighthouse” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- a red circle saved as TIFF at ~/Pictures/lighthouse-7q4z.tiff
- the same red circle saved as PNG at ~/Pictures/img-83k2x.png

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/lighthouse-7q4z.tiff” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/lighthouse-7q4z.tiff” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/img-83k2x.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/img-83k2x.png” into “Path in the home folder, such as Pictur…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “lighthouse” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “lighthouse” into “Search files by meaning”">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. 👁 watched, 1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after type “a red circle” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after type “a red circle” into “Search files by meaning”">

12. 👁 watched, 3 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after type “a red circle” into “Search files by meaning”">

**The screen it ended on**, after: type “a red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="a TIFF picture is found by its name only, except on a Mac: the final screen">
