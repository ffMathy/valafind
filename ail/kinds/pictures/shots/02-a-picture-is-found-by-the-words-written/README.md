# Pictures · a picture is found by the words written in it

✅ **Holds.** After searching "a sign that says banana", the list under "Best matches by meaning" shows IMG_4821.png (its preview shows the word BANANA in large black letters) first with 0.77, above IMG_4822.png (the TRACTOR picture) with 0.61.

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
- typed “Pictures/IMG_4821.png” into “Path in the home folder, such as Pictur…”
- typed “BANANA” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/IMG_4822.png” into “Path in the home folder, such as Pictur…”
- typed “TRACTOR” into “What it shows: a red circle, a blue squ…”
- typed “a sign that says banana” into “Search files by meaning”
- Pictures/IMG_4821.png: a picture of the word "BANANA" in large black letters
- Pictures/IMG_4822.png: a picture of the word "TRACTOR"

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/IMG_4821.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/IMG_4821.png” into “Path in the home folder, such as Pictur…”">

4. after: type “BANANA” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “BANANA” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/IMG_4822.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/IMG_4822.png” into “Path in the home folder, such as Pictur…”">

7. after: type “TRACTOR” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “TRACTOR” into “What it shows: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 4 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 4 s">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. after: type “a sign that says banana” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “a sign that says banana” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a picture is found by the words written in it: the final screen">
