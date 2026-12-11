# Pictures · PNG, JPEG, GIF, BMP and WebP pictures are all read

✅ **Holds.** Searching "a red circle" lists qz7k-a.webp, .jpg, .gif, .bmp and .png (each 0.76, each with a red-circle thumbnail) above wx3m-b.png (0.65, blue square thumbnail).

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
- typed “Pictures/qz7k-a.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- typed “Pictures/qz7k-a.jpg” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz7k-a.gif” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz7k-a.bmp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/qz7k-a.webp” into “Path in the home folder, such as Pictur…”
- typed “Pictures/wx3m-b.png” into “Path in the home folder, such as Pictur…”
- typed “a blue square” into “What it shows: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- a red circle saved as ~/Pictures/qz7k-a.png, .jpg, .gif, .bmp and .webp
- a blue square saved as ~/Pictures/wx3m-b.png

**Steps** (22)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a picture” in “Tool to run”">

2. before: type “Pictures/qz7k-a.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pictures/qz7k-a.png” into “Path in the home folder, such as Pictur…”">

3. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Pictures/qz7k-a.jpg” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/qz7k-a.jpg” into “Path in the home folder, such as Pictur…”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: type “Pictures/qz7k-a.gif” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Pictures/qz7k-a.gif” into “Path in the home folder, such as Pictur…”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: type “Pictures/qz7k-a.bmp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Pictures/qz7k-a.bmp” into “Path in the home folder, such as Pictur…”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: type “Pictures/qz7k-a.webp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “Pictures/qz7k-a.webp” into “Path in the home folder, such as Pictur…”">

14. before: click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Run tool”">

15. before: wait 1.5 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 1.5 s">

16. before: type “Pictures/wx3m-b.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “Pictures/wx3m-b.png” into “Path in the home folder, such as Pictur…”">

17. before: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “a blue square” into “What it shows: a red circle, a blue squ…”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: wait 1.5 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1.5 s">

20. before: wait 3 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 3 s">

21. before: wait 4 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 4 s">

22. before: wait 2 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="PNG, JPEG, GIF, BMP and WebP pictures are all read: the final screen">
