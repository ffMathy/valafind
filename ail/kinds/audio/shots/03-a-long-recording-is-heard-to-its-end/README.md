# Audio · a long recording is heard to its end

✅ **Holds.** For "a weather forecast" the list shows rec_0417.wav (150 s of silence, then the forecast) first at 0.75, above rec_0932.wav (steady tone) at 0.58. The footer reads "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a long recording is heard to its end
Given a WAV recording of 150 seconds of silence followed by the forecast, and a WAV of a steady tone, both
indexed (the footer reads "Up to date") before anything is typed in the search box
When the user searches for "a weather forecast"
Then the long recording is listed above the tone
```

**Test data**

- chose “Make a recording” in “Tool to run”
- typed “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”
- typed “150 seconds of silence, then the foreca…” into “What it holds: a steady tone, the forec…”
- typed “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”
- typed “a steady tone” into “What it holds: a steady tone, the forec…”
- chose “List the home folder” in “Tool to run”
- typed “a weather forecast” into “Search files by meaning”
- ~/Music/rec_0417.wav: a WAV of 150 seconds of silence followed by the weather forecast
- ~/Music/rec_0932.wav: a WAV of a steady tone

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a recording” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a recording” in “Tool to run”">

2. before: type “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”">

3. before: type “150 seconds of silence, then the foreca…” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “150 seconds of silence, then the foreca…” into “What it holds: a steady tone, the forec…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”">

6. before: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “a steady tone” into “What it holds: a steady tone, the forec…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 3 s">

9. before: wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 5 s">

10. before: wait 10 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 10 s">

11. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-11.png" width="320" alt="step 11: before: choose “List the home folder” in “Tool to run”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 2 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 2 s">

14. before: wait 15 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 15 s">

15. before: wait 3 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a long recording is heard to its end: the final screen">
