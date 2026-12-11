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

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a recording” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a recording” in “Tool to run”">

3. after: type “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Music/rec_0417.wav” into “Path in the home folder, such as Music/…”">

4. after: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “the forecast” into “What it holds: a steady tone, the forec…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”">

7. after: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a steady tone” into “What it holds: a steady tone, the forec…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a recording is found by what is said in it: the final screen">
