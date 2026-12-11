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

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a picture” in “Tool to run”">

3. after: type “Pictures/qz7k-a.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pictures/qz7k-a.png” into “Path in the home folder, such as Pictur…”">

4. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Pictures/qz7k-a.jpg” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/qz7k-a.jpg” into “Path in the home folder, such as Pictur…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “Pictures/qz7k-a.gif” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Pictures/qz7k-a.gif” into “Path in the home folder, such as Pictur…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 1.5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1.5 s">

12. after: type “Pictures/qz7k-a.bmp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Pictures/qz7k-a.bmp” into “Path in the home folder, such as Pictur…”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “Pictures/qz7k-a.webp” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Pictures/qz7k-a.webp” into “Path in the home folder, such as Pictur…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 1.5 s">

17. after: type “Pictures/wx3m-b.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “Pictures/wx3m-b.png” into “Path in the home folder, such as Pictur…”">

18. after: type “a blue square” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “a blue square” into “What it shows: a red circle, a blue squ…”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 1.5 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1.5 s">

21. after: wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 3 s">

22. after: wait 4 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 4 s">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="PNG, JPEG, GIF, BMP and WebP pictures are all read: the final screen">
