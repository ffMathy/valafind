# Pictures · a picture is found by what it shows

✅ **Holds.** Searching "a red circle" listed the red circle qx71.png (0.76) above the blue square zk48.png (0.65). Searching "a blue square" now lists the blue square zk48.png (0.79) above the red circle qx71.png (0.68).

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
- typed “Pictures/qx71.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/zk48.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “zk48” into “Search files by meaning”
- typed “a blue square” into “Search files by meaning”
- Pictures/qx71.png: a picture of a red circle, with a name that means nothing
- Pictures/zk48.png: a picture of a blue square, with a name that means nothing

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qx71.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qx71.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/zk48.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/zk48.png” into “Path in the home folder, such as Pictur…”">

7. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “a red circle” into “Search files by meaning”">

10. after: wait 10 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 10 s">

11. after: type “zk48” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “zk48” into “Search files by meaning”">

12. 👁 watched, 1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after type “a red circle” into “Search files by meaning”">

13. 👁 watched, 2 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after type “a red circle” into “Search files by meaning”">

14. 👁 watched, type “a blue square” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, type “a blue square” into “Search files by meaning”">

15. 👁 watched, 1.1 s after type “a blue square” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after type “a blue square” into “Search files by meaning”">

16. 👁 watched, 2 s after type “a blue square” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after type “a blue square” into “Search files by meaning”">

17. 👁 watched, 3 s after type “a blue square” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after type “a blue square” into “Search files by meaning”">

18. 👁 watched, 4 s after type “a blue square” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 4 s after type “a blue square” into “Search files by meaning”">

**The screen it ended on**, after: type “a red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="a picture is found by what it shows: the final screen">
