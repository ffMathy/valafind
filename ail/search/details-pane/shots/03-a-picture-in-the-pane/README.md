# DetailsPane · a picture in the pane

✅ **Holds.** With sunset_beach.png chosen (the only result, highlighted), the pane shows its thumbnail icon, the name, "~/Pictures", "PNG · 7.3 KB · Modified Today 13:02" and Match 0.76. Below that, the picture (a red circle) fills the space between the match row and the buttons. There is no "Why it matched" or "Preview" heading in the pane, and "Open", "Show in Files" and "Copy Path" are at the bottom. Because of the white background I can't see the picture's exact edges, but it sits centred across the full width of the pane's free space.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a picture in the pane
Given a picture is the chosen result
Then the pane shows the picture as large as fits, in place of "Why it matched" and "Preview"
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/sunset_beach.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- a PNG picture ~/Pictures/sunset_beach.png showing a red circle, saved with the desktop tool and indexed after a normal restart of Valafind

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/sunset_beach.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/sunset_beach.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a red circle” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 8 s">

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

17. after: wait 10 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 10 s">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a picture in the pane: the final screen">
