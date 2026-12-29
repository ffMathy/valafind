# DetailsPane · a picture in the pane

✅ **Holds.** With rotated.jpg as the chosen result, the pane shows the picture directly under the "Match" row, with no "Why it matched" or "Preview" heading. The picture spans the pane's inner width: its blue block is centred with equal white margins of its own, and the scrollable height (about 390 px, from the scrollbar) is what an upright picture of about 2:3 has at the full inner width of about 258 px. It is taller than the space left, so the pane has a scrollbar with more below; Page down scrolled the earlier picture, red_circle.png, in the same pane.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture in the pane
Given a picture is the chosen result
Then the pane shows the picture as wide as the pane (one taller than the space left scrolls), in place of
"Why it matched" and "Preview"
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- chose “Copy a sample file” in “Tool to run”
- typed “rotated.jpg” into “Sample: speech.wav or speech.mp3 (a wea…”
- typed “Pictures/rotated.jpg” into “Path in the home folder”
- typed “rotated.jpg” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Pictures/rotated.jpg” into “Path in the home folder, such as .confi…”
- ~/Pictures/red_circle.png, a saved picture of a red circle
- ~/Pictures/rotated.jpg, a copied sample picture (a blue block on white, stored sideways and shown upright), indexed and chosen by searching "rotated.jpg"

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/red_circle.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: wait 10 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 10 s">

8. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “a red circle” into “Search files by meaning”">

9. after: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Copy a sample file” in “Tool to run”">

10. after: type “rotated.jpg” into “Sample: speech.wav or speech.mp3 (a wea…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “rotated.jpg” into “Sample: speech.wav or speech.mp3 (a wea…”">

11. after: type “Pictures/rotated.jpg” into “Path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Pictures/rotated.jpg” into “Path in the home folder”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 8 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 8 s">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: click “Page down”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Page down”">

18. after: wait 15 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 15 s">

19. after: type “rotated.jpg” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “rotated.jpg” into “Search files by meaning”">

20. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Show a file of the home folder” in “Tool to run”">

21. after: type “Pictures/rotated.jpg” into “Path in the home folder, such as .confi…”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “Pictures/rotated.jpg” into “Path in the home folder, such as .confi…”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a picture in the pane: the final screen">
