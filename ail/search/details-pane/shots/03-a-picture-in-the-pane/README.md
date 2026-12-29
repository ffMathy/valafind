# DetailsPane · a picture in the pane

✅ **Holds.** With rotated.jpg as the chosen result, the pane shows the picture under the Match row, and neither "Why it matched" nor "Preview" appears. The picture fills the pane's content width: its blue area is centred, with the same white margins as in the file's own thumbnail, and the scrollbar's proportions fit an upright picture drawn at full width. It is taller than the space left, and it scrolled with Page down and back with Page up.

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
- typed “red circle” into “Search files by meaning”
- chose “Copy a sample file” in “Tool to run”
- typed “rotated.jpg” into “Sample: speech.wav or speech.mp3 (a wea…”
- typed “Pictures/rotated.jpg” into “Path in the home folder”
- typed “picture” into “Search files by meaning”
- typed “a picture” into “Search files by meaning”
- ~/Pictures/red_circle.png, a saved picture of a red circle
- ~/Pictures/rotated.jpg, a copied sample picture: a blue area on white, taller than the pane's space
- the search "a picture", which listed both pictures, with rotated.jpg then chosen

**Steps** (35)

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

6. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a red circle” into “Search files by meaning”">

7. after: wait 10 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 10 s">

8. after: type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “” into “Search files by meaning”">

9. after: type “red circle” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “red circle” into “Search files by meaning”">

10. after: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Copy a sample file” in “Tool to run”">

11. after: type “rotated.jpg” into “Sample: speech.wav or speech.mp3 (a wea…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “rotated.jpg” into “Sample: speech.wav or speech.mp3 (a wea…”">

12. after: type “Pictures/rotated.jpg” into “Path in the home folder”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Pictures/rotated.jpg” into “Path in the home folder”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 8 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 8 s">

15. after: wait 10 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 10 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

18. 👁 watched, 1.5 s after type “picture” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after type “picture” into “Search files by meaning”">

19. 👁 watched, 3.1 s after type “picture” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after type “picture” into “Search files by meaning”">

20. 👁 watched, 4.6 s after type “picture” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 4.6 s after type “picture” into “Search files by meaning”">

21. 👁 watched, 6 s after type “picture” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 6 s after type “picture” into “Search files by meaning”">

22. after: type “picture” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “picture” into “Search files by meaning”">

23. after: click “Page down”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Page down”">

24. 👁 watched, 1 s after type “a picture” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after type “a picture” into “Search files by meaning”">

25. 👁 watched, 2 s after type “a picture” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after type “a picture” into “Search files by meaning”">

26. 👁 watched, 3 s after type “a picture” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after type “a picture” into “Search files by meaning”">

27. 👁 watched, click “rotated.jpg”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, click “rotated.jpg”">

28. 👁 watched, 1.1 s after click “rotated.jpg”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1.1 s after click “rotated.jpg”">

29. 👁 watched, click “Page down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, click “Page down”">

30. 👁 watched, 1 s after click “Page down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1 s after click “Page down”">

31. 👁 watched, 2 s after click “Page down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2 s after click “Page down”">

32. after: type “a picture” into “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: after: type “a picture” into “Search files by meaning”">

33. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-33.png" width="512" alt="step 33: after: choose “Save a picture” in “Tool to run”">

34. 👁 watched, 0.5 s after click “Page up”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 0.5 s after click “Page up”">

35. 👁 watched, 1 s after click “Page up”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1 s after click “Page up”">

**The screen it ended on**, after: click “Page up”

<img src="final.png" width="512" alt="a picture in the pane: the final screen">
