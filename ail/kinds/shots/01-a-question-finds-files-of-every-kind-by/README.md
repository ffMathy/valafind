# KindsOfFiles · a question finds files of every kind by what they hold

✅ **Holds.** Searching "looking after the vegetable garden" listed item-a.txt (the note) first at 0.67, above item-c.wav (0.58) and item-b.png (0.54). Searching "a red circle" listed item-b.png (the picture) first at 0.76, above item-a.txt (0.65) and item-c.wav (0.59). Searching "a weather forecast" lists item-c.wav (the recording) first at 0.76, above item-a.txt (0.61) and item-b.png (0.59). The file names say nothing about what the files hold.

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
- a note ~/Documents/item-a.txt saying "Remember to water the tomato plants every morning before work."
- a picture ~/Pictures/item-b.png of a red circle
- a recording ~/Music/item-c.wav of a weather forecast read out

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/item-a.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/item-a.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Remember to water the tomato plants eve…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Remember to water the tomato plants eve…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a picture” in “Tool to run”">

6. after: type “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”">

7. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Make a recording” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Make a recording” in “Tool to run”">

10. after: type “Music/item-c.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Music/item-c.wav” into “Path in the home folder, such as Music/…”">

11. after: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “the forecast” into “What it holds: a steady tone, the forec…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 3 s">

14. after: type “looking after the vegetable garden” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “looking after the vegetable garden” into “Search files by meaning”">

15. after: wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 2 s">

16. after: type “a red circle” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “a red circle” into “Search files by meaning”">

17. after: wait 2 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 2 s">

18. after: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a question finds files of every kind by what they hold: the final screen">
