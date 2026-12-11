# Pictures · a picture is found by the words written in it

✅ **Holds.** Searching "a sign that says banana" lists qz7k4.png (the BANANA picture, which the details show as "BANANA") first at 0.77, above wm2p9.png (TRACTOR) at 0.61.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture is found by the words written in it
Given a picture of the word "BANANA" in large black letters and one of the word "TRACTOR"
When the user searches for "a sign that says banana"
Then the picture of "BANANA" is listed above the other
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/qz7k4.png” into “Path in the home folder, such as Pictur…”
- typed “BANANA” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/wm2p9.png” into “Path in the home folder, such as Pictur…”
- typed “TRACTOR” into “What it shows: a red circle, a blue squ…”
- typed “a sign that says banana” into “Search files by meaning”
- ~/Pictures/qz7k4.png: a picture of the word BANANA
- ~/Pictures/wm2p9.png: a picture of the word TRACTOR

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qz7k4.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qz7k4.png” into “Path in the home folder, such as Pictur…”">

4. after: type “BANANA” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “BANANA” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/wm2p9.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/wm2p9.png” into “Path in the home folder, such as Pictur…”">

7. after: type “TRACTOR” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “TRACTOR” into “What it shows: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

12. after: type “a sign that says banana” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “a sign that says banana” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a picture is found by the words written in it: the final screen">
