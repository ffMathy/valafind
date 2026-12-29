# Pictures · PNG, JPEG, GIF, BMP and WebP pictures are all read

✅ **Holds.** Searching for "a red circle" shows 6 results: qz-4105.webp, qz-4102.jpg, qz-4103.gif, qz-4104.bmp and qz-4101.png (the red circles, 0.76 each) are all listed above qz-4106.png (the blue square, 0.66), which is last.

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
- typed “Pictures/qz-4101.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/qz-4102.jpg” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz-4103.gif” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz-4104.bmp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz-4105.webp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz-4106.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- typed “a blue square” into “Search files by meaning”
- ~/Pictures/qz-4101.png: a red circle as PNG
- ~/Pictures/qz-4102.jpg: the same red circle as JPEG
- ~/Pictures/qz-4103.gif: the same red circle as GIF
- ~/Pictures/qz-4104.bmp: the same red circle as BMP
- ~/Pictures/qz-4105.webp: the same red circle as WebP
- ~/Pictures/qz-4106.png: a blue square as PNG

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qz-4101.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qz-4101.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/qz-4102.jpg” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/qz-4102.jpg” into “Path in the home folder, such as Pictur…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Pictures/qz-4103.gif” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Pictures/qz-4103.gif” into “Path in the home folder, such as Pictur…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. after: type “Pictures/qz-4104.bmp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Pictures/qz-4104.bmp” into “Path in the home folder, such as Pictur…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “Pictures/qz-4105.webp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Pictures/qz-4105.webp” into “Path in the home folder, such as Pictur…”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Pictures/qz-4106.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Pictures/qz-4106.png” into “Path in the home folder, such as Pictur…”">

16. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “a red circle” into “Search files by meaning”">

19. after: wait 5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 5 s">

20. after: type “” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “” into “Search files by meaning”">

21. after: type “a blue square” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “a blue square” into “Search files by meaning”">

22. 👁 watched, 1 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after type “a red circle” into “Search files by meaning”">

23. 👁 watched, 2 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2 s after type “a red circle” into “Search files by meaning”">

24. 👁 watched, 3 s after type “a red circle” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 3 s after type “a red circle” into “Search files by meaning”">

**The screen it ended on**, after: type “a red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="PNG, JPEG, GIF, BMP and WebP pictures are all read: the final screen">
