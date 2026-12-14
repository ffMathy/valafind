# Pictures · a picture is found by what it shows

✅ **Holds.** For "a red circle", qx7k.png (the red circle) was listed above zr42.png (the blue square), at 0.76 against 0.67. For "a blue square", zr42.png is now listed first at 0.79 and qx7k.png second at 0.66, and the details show zr42.png as a blue square.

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
- typed “Pictures/qx7k.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/zr42.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “a red circle ” into “Search files by meaning”
- typed “a blue square” into “Search files by meaning”
- ~/Pictures/qx7k.png: a picture of a red circle
- ~/Pictures/zr42.png: a picture of a blue square

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qx7k.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qx7k.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/zr42.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/zr42.png” into “Path in the home folder, such as Pictur…”">

7. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “a red circle” into “Search files by meaning”">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: type “a red circle ” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “a red circle ” into “Search files by meaning”">

**The screen it ended on**, after: type “a blue square” into “Search files by meaning”

<img src="final.png" width="512" alt="a picture is found by what it shows: the final screen">
