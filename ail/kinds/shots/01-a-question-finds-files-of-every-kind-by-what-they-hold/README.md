# KindsOfFiles · a question finds files of every kind by what they hold

✅ **Holds.** Each search put the file that holds the answer first. "looking after the vegetable garden": item-c.txt (the tomato note) 0.65, above item-a.wav 0.58 and item-b.png 0.54. "a red circle": item-b.png (red circle picture) 0.76, above item-c.txt 0.64 and item-a.wav 0.60. "a weather forecast": item-a.wav (forecast recording) 0.76, above item-c.txt 0.59 and item-b.png 0.59. The file names say nothing about what the files hold.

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
- typed “Music/item-a.wav” into “Path in the home folder, such as Music/…”
- typed “the forecast” into “What it holds: a steady tone, the forec…”
- chose “Save a picture” in “Tool to run”
- typed “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”
- typed “a red circle” into “What it shows: a red circle, a blue squ…”
- chose “Save a text file” in “Tool to run”
- typed “Documents/item-c.txt” into “Path in the home folder, such as Docume…”
- typed “Remember to water the tomato plants eve…” into “Contents”
- typed “looking after the vegetable garden” into “Search files by meaning”
- typed “a red circle” into “Search files by meaning”
- typed “a weather forecast” into “Search files by meaning”
- a recording ~/Music/item-a.wav of a weather forecast being read out (Make a recording, 'the forecast')
- a picture ~/Pictures/item-b.png of a red circle
- a note ~/Documents/item-c.txt saying "Remember to water the tomato plants every morning before work."

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a recording” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a recording” in “Tool to run”">

2. before: type “Music/item-a.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Music/item-a.wav” into “Path in the home folder, such as Music/…”">

3. before: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “the forecast” into “What it holds: a steady tone, the forec…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: choose “Save a picture” in “Tool to run”<br>
   <img src="step-05.png" width="320" alt="step 5: before: choose “Save a picture” in “Tool to run”">

6. before: type “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Pictures/item-b.png” into “Path in the home folder, such as Pictur…”">

7. before: type “a red circle” into “What it shows: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “a red circle” into “What it shows: a red circle, a blue squ…”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-10.png" width="320" alt="step 10: before: choose “Save a text file” in “Tool to run”">

11. before: type “Documents/item-c.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Documents/item-c.txt” into “Path in the home folder, such as Docume…”">

12. before: type “Remember to water the tomato plants eve…” into “Contents”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Remember to water the tomato plants eve…” into “Contents”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 2 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 2 s">

15. before: wait 2 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 2 s">

16. before: wait 2 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 2 s">

17. before: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “a weather forecast” into “Search files by meaning”">

18. before: wait 2 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a question finds files of every kind by what they hold: the final screen">
