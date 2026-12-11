# Audio · a recording is found by what is said in it

✅ **Holds.** Searching "a weather forecast" lists 2 results: rec_0417.wav (the read-out forecast) first with 0.76, above rec_0932.wav (the steady 440 Hz tone) at 0.58. Neither name says what the file holds, so the forecast was found by what is said in it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a recording is found by what is said in it
Given a WAV recording in which a weather forecast is read out, and a WAV of a steady tone, with names that mean
nothing
When the user searches for "a weather forecast"
Then the forecast is listed above the tone
```

**Test data**

- chose “Make a recording” in “Tool to run”
- typed “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”
- typed “the forecast” into “What it holds: a steady tone, the forec…”
- typed “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”
- typed “a steady tone” into “What it holds: a steady tone, the forec…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Music/rec_0417.wav: a WAV of the weather forecast read out
- ~/Music/rec_0932.wav: a WAV of 5 seconds of a steady 440 Hz tone

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a recording” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a recording” in “Tool to run”">

2. before: type “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”">

3. before: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “the forecast” into “What it holds: a steady tone, the forec…”">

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

10. before: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “a weather forecast” into “Search files by meaning”">

11. before: wait 3 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a recording is found by what is said in it: the final screen">
