# Pictures · PNG, JPEG, GIF, BMP and WebP pictures are all read

✅ **Holds.** Searching "a red circle" lists c2vf6.webp, wb3m8.jpg, p4xr2.gif, h9tn5.bmp and qz7k1.png, each scored 0.76 with a red circle thumbnail, all above the blue square m8jd3.png (0.67), which is last.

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
- typed “Pictures/qz7k1.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/wb3m8.jpg” into “Path in the home folder, such as Pictur…”
- typed “Pictures/p4xr2.gif” into “Path in the home folder, such as Pictur…”
- typed “Pictures/h9tn5.bmp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/c2vf6.webp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/m8jd3.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- five red circles saved as ~/Pictures/qz7k1.png, wb3m8.jpg, p4xr2.gif, h9tn5.bmp, c2vf6.webp
- a blue square saved as ~/Pictures/m8jd3.png

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qz7k1.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qz7k1.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/wb3m8.jpg” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/wb3m8.jpg” into “Path in the home folder, such as Pictur…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Pictures/p4xr2.gif” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Pictures/p4xr2.gif” into “Path in the home folder, such as Pictur…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Pictures/h9tn5.bmp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Pictures/h9tn5.bmp” into “Path in the home folder, such as Pictur…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “Pictures/c2vf6.webp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Pictures/c2vf6.webp” into “Path in the home folder, such as Pictur…”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “Pictures/m8jd3.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Pictures/m8jd3.png” into “Path in the home folder, such as Pictur…”">

15. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: wait 3 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 3 s">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

**The screen it ended on**, after: type “a red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="PNG, JPEG, GIF, BMP and WebP pictures are all read: the final screen">
