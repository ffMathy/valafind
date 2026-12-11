# ResultRow · a picture's row

✅ **Holds.** The row for red_circle.png shows a small copy of the picture (the red circle on its rounded square) where a kind icon would be. Under the bold name "red_circle.png" there is only "~/Pictures · Today 00:49", with no excerpt line, and the match "0.81" is at the right. The tree names an empty HighlightedTextBlock, but it shows no text on screen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture's row
Given a picture among the results
Then its row shows a small cropped copy of the picture in place of the icon, and no excerpt
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “red circle” into “Search files by meaning”
- a picture ~/Pictures/red_circle.png showing a red circle, saved with the desktop tool and found by searching "red circle"

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “a red circle” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “a red circle” into “Search files by meaning”">

6. before: wait 5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 5 s">

7. before: wait 10 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 10 s">

8. before: wait 15 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 15 s">

9. before: wait 20 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 20 s">

10. before: wait 30 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 30 s">

11. before: click “Index status and preferences”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Index status and preferences”">

12. before: wait 30 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 30 s">

13. before: click “Cancel”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Cancel”">

14. before: click “Cancel”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Cancel”">

15. before: wait 2 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 2 s">

16. before: click “Images”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Images”">

**The screen it ended on**

<img src="final.png" width="480" alt="a picture's row: the final screen">
