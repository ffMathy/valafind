# ResultRow · a picture's row

✅ **Holds.** The result row for circle.png shows a small copy of the picture (the red circle) in the rounded square where the icon would be, and under the name only "~/Pictures · Today 12:23", with no excerpt line.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture's row
Given a picture among the results
Then its row shows a small cropped copy of the picture in place of the icon, and no excerpt
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/circle.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “red circle” into “Search files by meaning”
- a picture Pictures/circle.png in the home folder, showing a red circle

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/circle.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/circle.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a red circle” into “Search files by meaning”">

7. after: wait 10 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 10 s">

8. after: click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Index status and preferences”">

9. after: click “Cancel”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Cancel”">

10. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

11. after: click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Tap”">

12. 👁 watched, 1 s after type “red circle” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after type “red circle” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “red circle” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after type “red circle” into “Search files by meaning”">

14. 👁 watched, 3 s after type “red circle” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after type “red circle” into “Search files by meaning”">

15. 👁 watched, 4 s after type “red circle” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 4 s after type “red circle” into “Search files by meaning”">

**The screen it ended on**, after: type “red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="a picture's row: the final screen">
