# ResultRow · a picture's row

✅ **Holds.** After restarting Valafind and searching "red circle", the row for red_barn.png shows a small copy of the picture (the red circle) in the 38×38 icon spot instead of a kind glyph. Under the name it has only "~/Pictures · Today 13:04", with no excerpt line. The accessibility tree does list an element named "HighlightedTextBlock" in the row, but it shows no text on screen.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture's row
Given a picture among the results
Then its row shows a small cropped copy of the picture in place of the icon, and no excerpt
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/red_barn.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “red circle” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- a picture Pictures/red_barn.png showing a red circle, saved through the desktop tools

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/red_barn.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/red_barn.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “red circle” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “red circle” into “Search files by meaning”">

7. after: wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 3 s">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 20 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 20 s">

12. after: wait 30 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 30 s">

13. after: wait 30 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 30 s">

14. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

15. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “as normal” into “How it starts: as normal, without the m…”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: wait 5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 5 s">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

19. after: type “red circle” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “red circle” into “Search files by meaning”">

**The screen it ended on**, after: wait 4 s

<img src="final.png" width="512" alt="a picture's row: the final screen">
