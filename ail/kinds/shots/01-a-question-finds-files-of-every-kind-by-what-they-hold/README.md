# KindsOfFiles · a question finds files of every kind by what they hold

✅ **Holds.** All three searches put the right file first. "looking after the vegetable garden" listed item-a.txt (the note) 0.67 above item-c.wav 0.58 and item-b.png 0.54. "a red circle" listed item-b.png (the picture) 0.76 above item-a.txt 0.65 and item-c.wav 0.59. "a weather forecast" now lists item-c.wav (the recording) 0.76 above item-a.txt 0.61 and item-b.png 0.59. The names item-a/b/c say nothing about what the files hold.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a question finds files of every kind by what they hold
Given a recording in which a weather forecast is read out
And a picture of a red circle
And a note that says "Remember to water the tomato plants every morning before work."
And their names say nothing about what they hold
When the user searches for "looking after the vegetable garden"
Then the note is listed above the recording and the picture
When the user searches for "a red circle"
Then the picture is listed above the recording and the note
When the user searches for "a weather forecast"
Then the recording is listed above the picture and the note
```

**Test data**

- typed “Documents/item-a.txt” into “Path in the home folder, such as Docume…”
- typed “Remember to water the tomato plants eve…” into “Contents”
- chose “Save a picture” in “Tool to run”
- typed “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- chose “Make a recording” in “Tool to run”
- typed “Music/item-c.wav” into “Path in the home folder, such as Music/…”
- typed “the forecast” into “What it holds: a steady tone, the forec…”
- typed “looking after the vegetable garden” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- typed “a weather forecast” into “Search files by meaning”
- ~/Documents/item-a.txt, a note saying "Remember to water the tomato plants every morning before work."
- ~/Pictures/item-b.png, a picture of a red circle
- ~/Music/item-c.wav, a recording of a weather forecast read out

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/item-a.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/item-a.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Remember to water the tomato plants eve…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Remember to water the tomato plants eve…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Save a picture” in “Tool to run”">

5. before: type “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”">

6. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 2 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 2 s">

9. before: choose “Make a recording” in “Tool to run”<br>
   <img src="step-09.png" width="320" alt="step 9: before: choose “Make a recording” in “Tool to run”">

10. before: type “Music/item-c.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Music/item-c.wav” into “Path in the home folder, such as Music/…”">

11. before: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “the forecast” into “What it holds: a steady tone, the forec…”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 2 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 2 s">

14. before: wait 3 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 3 s">

15. before: wait 1.5 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 1.5 s">

16. before: type “a red circle” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “a red circle” into “Search files by meaning”">

17. before: wait 1.5 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 1.5 s">

18. before: wait 1.5 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a question finds files of every kind by what they hold: the final screen">
