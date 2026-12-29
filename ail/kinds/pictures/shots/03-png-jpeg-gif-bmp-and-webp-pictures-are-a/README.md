# Pictures · PNG, JPEG, GIF, BMP and WebP pictures are all read

✅ **Holds.** With all six pictures indexed ("Up to date"), searching "a red circle" lists qx7105.webp, qx7102.jpg, qx7103.gif, qx7104.bmp and qx7101.png, each at 0.76 with a red circle thumbnail, above the blue square qx7106.png at 0.66, which is last.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: PNG, JPEG, GIF, BMP and WebP pictures are all read
Given the same red circle saved as PNG, JPEG, GIF, BMP and WebP, and a blue square as PNG
When the user searches for "a red circle"
Then each of the five circles is listed above the square
```

**Test data**

- chose “Save a picture” in “Tool to run”
- typed “Pictures/qx7101.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/qx7102.jpg” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qx7103.gif” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qx7104.bmp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qx7105.webp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qx7106.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “a blue square” into “Search files by meaning”
- ~/Pictures/qx7101.png: a red circle saved as PNG
- ~/Pictures/qx7102.jpg: a red circle saved as JPEG
- ~/Pictures/qx7103.gif: a red circle saved as GIF
- ~/Pictures/qx7104.bmp: a red circle saved as BMP
- ~/Pictures/qx7105.webp: a red circle saved as WebP
- ~/Pictures/qx7106.png: a blue square saved as PNG

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qx7101.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qx7101.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/qx7102.jpg” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/qx7102.jpg” into “Path in the home folder, such as Pictur…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: type “Pictures/qx7103.gif” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Pictures/qx7103.gif” into “Path in the home folder, such as Pictur…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Pictures/qx7104.bmp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Pictures/qx7104.bmp” into “Path in the home folder, such as Pictur…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “Pictures/qx7105.webp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Pictures/qx7105.webp” into “Path in the home folder, such as Pictur…”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Pictures/qx7106.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Pictures/qx7106.png” into “Path in the home folder, such as Pictur…”">

16. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “a red circle” into “Search files by meaning”">

19. after: wait 5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 5 s">

20. after: type “a blue square” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “a blue square” into “Search files by meaning”">

21. after: wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 3 s">

22. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “a red circle” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="PNG, JPEG, GIF, BMP and WebP pictures are all read: the final screen">
