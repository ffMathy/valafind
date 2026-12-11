# Pictures · PNG, JPEG, GIF, BMP and WebP pictures are all read

✅ **Holds.** Searching "a red circle" lists qz7k5.webp, qz7k2.jpg, qz7k3.gif, qz7k4.bmp and qz7k1.png, each at 0.76 with a red-circle thumbnail. The blue square wp9m.png comes last at 0.67, so each of the five circles is listed above the square.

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
- typed “Pictures/qz7k2.jpg” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz7k3.gif” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz7k4.bmp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz7k5.webp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/wp9m.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- ~/Pictures/qz7k1.png, qz7k2.jpg, qz7k3.gif, qz7k4.bmp, qz7k5.webp: a red circle in each format
- ~/Pictures/wp9m.png: a blue square

**Steps** (24)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/qz7k1.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/qz7k1.png” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Pictures/qz7k2.jpg” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/qz7k2.jpg” into “Path in the home folder, such as Pictur…”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: type “Pictures/qz7k3.gif” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Pictures/qz7k3.gif” into “Path in the home folder, such as Pictur…”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: type “Pictures/qz7k4.bmp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Pictures/qz7k4.bmp” into “Path in the home folder, such as Pictur…”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 1.5 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 1.5 s">

14. before: type “Pictures/qz7k5.webp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “Pictures/qz7k5.webp” into “Path in the home folder, such as Pictur…”">

15. before: click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Run tool”">

16. before: wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1.5 s">

17. before: type “Pictures/wp9m.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “Pictures/wp9m.png” into “Path in the home folder, such as Pictur…”">

18. before: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “a blue square” into “What it shows: a red circle, a blue squ…”">

19. before: click “Run tool”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Run tool”">

20. before: wait 1.5 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 1.5 s">

21. before: wait 3 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 3 s">

22. before: wait 3 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 3 s">

23. before: type “a red circle” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “a red circle” into “Search files by meaning”">

24. before: wait 2 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="PNG, JPEG, GIF, BMP and WebP pictures are all read: the final screen">
