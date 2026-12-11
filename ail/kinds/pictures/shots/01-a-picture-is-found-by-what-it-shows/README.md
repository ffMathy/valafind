# Pictures · a picture is found by what it shows

✅ **Holds.** Searching "a red circle" listed qx7k-0413.png (the red circle, 0.76) above zm2p-8821.png (the blue square, 0.64). Searching "a blue square" now lists zm2p-8821.png (0.79) above qx7k-0413.png (0.67), and both the screen and the accessibility tree show that order.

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
- typed “Pictures/qx7k-0413.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/zm2p-8821.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “a blue square” into “Search files by meaning”
- ~/Pictures/qx7k-0413.png: a picture of a red circle
- ~/Pictures/zm2p-8821.png: a picture of a blue square

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qx7k-0413.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qx7k-0413.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/zm2p-8821.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/zm2p-8821.png” into “Path in the home folder, such as Pictur…”">

7. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: wait 4 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 4 s">

11. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “a red circle” into “Search files by meaning”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: type “a blue square” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “a blue square” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a picture is found by what it shows: the final screen">
