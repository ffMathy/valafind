# KindsOfFiles · a question finds files of every kind by what they hold

✅ **Holds.** Searching "looking after the vegetable garden" listed item-03.txt (0.69) above item-07.wav (0.58) and item-12.png (0.55). Searching "a red circle" listed item-12.png (0.76) above item-03.txt (0.63) and item-07.wav (0.60). Searching "a weather forecast" now lists item-07.wav (0.76) above item-12.png (0.60) and item-03.txt (0.60). In each case the file whose content matches the query is on top, although none of the names say what the files hold.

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

- chose “Make a recording” in “Tool to run”
- typed “Music/item-07.wav” into “Path in the home folder, such as Music/…”
- typed “the forecast” into “What it holds: a steady tone, the forec…”
- chose “Save a picture” in “Tool to run”
- typed “Pictures/item-12.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- chose “Save a text file” in “Tool to run”
- typed “Documents/item-03.txt” into “Path in the home folder, such as Docume…”
- typed “Remember to water the tomato plants eve…” into “Contents”
- typed “looking after the vegetable garden” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- typed “a weather forecast” into “Search files by meaning”
- recording ~/Music/item-07.wav holding a weather forecast read out
- picture ~/Pictures/item-12.png showing a red circle
- note ~/Documents/item-03.txt saying "Remember to water the tomato plants every morning before work."

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a recording” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a recording” in “Tool to run”">

3. after: type “Music/item-07.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Music/item-07.wav” into “Path in the home folder, such as Music/…”">

4. after: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “the forecast” into “What it holds: a steady tone, the forec…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: choose “Save a picture” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Save a picture” in “Tool to run”">

7. after: type “Pictures/item-12.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Pictures/item-12.png” into “Path in the home folder, such as Pictur…”">

8. after: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “a red circle” into “What it shows: a red circle, a blue squ…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Save a text file” in “Tool to run”">

12. after: type “Documents/item-03.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Documents/item-03.txt” into “Path in the home folder, such as Docume…”">

13. after: type “Remember to water the tomato plants eve…” into “Contents”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Remember to water the tomato plants eve…” into “Contents”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1.5 s">

16. after: wait 3 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 3 s">

17. after: wait 2 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 2 s">

18. after: wait 2 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 2 s">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a question finds files of every kind by what they hold: the final screen">
