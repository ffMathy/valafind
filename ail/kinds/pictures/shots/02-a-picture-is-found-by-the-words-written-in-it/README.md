# Pictures · a picture is found by the words written in it

✅ **Holds.** Searching "a sign that says banana" lists qz7.png (the picture of "BANANA", match 0.77) first, above mv3.png (the picture of "TRACTOR", match 0.62). The preview of qz7.png shows the word BANANA.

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
- typed “Pictures/qz7.png” into “Path in the home folder, such as Pictur…”
- typed “BANANA” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/mv3.png” into “Path in the home folder, such as Pictur…”
- typed “TRACTOR” into “What it shows: a red circle, a blue squ…”
- typed “a sign that says banana” into “Search files by meaning”
- ~/Pictures/qz7.png: a picture of the word "BANANA" in large black letters
- ~/Pictures/mv3.png: a picture of the word "TRACTOR"

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/qz7.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/qz7.png” into “Path in the home folder, such as Pictur…”">

3. before: type “BANANA” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “BANANA” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Pictures/mv3.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/mv3.png” into “Path in the home folder, such as Pictur…”">

6. before: type “TRACTOR” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “TRACTOR” into “What it shows: a red circle, a blue squ…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 3 s">

9. before: wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 5 s">

10. before: wait 2 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a picture is found by the words written in it: the final screen">
