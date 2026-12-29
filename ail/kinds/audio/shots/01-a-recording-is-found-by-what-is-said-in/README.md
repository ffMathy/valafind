# Audio · a recording is found by what is said in it

✅ **Holds.** After searching for "a weather forecast", the results list shows rec_0417.wav (the WAV with the forecast read out) first with a match of 0.76, above rec_0932.wav (the steady tone) with 0.58.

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
- ~/Music/rec_0417.wav: a WAV recording in which the weather forecast is read out
- ~/Music/rec_0932.wav: a WAV of 5 seconds of a steady 440 Hz tone

**Steps** (15)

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

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Music/rec_0932.wav” into “Path in the home folder, such as Music/…”">

8. after: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “a steady tone” into “What it holds: a steady tone, the forec…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 4 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 4 s">

11. after: wait 8 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 8 s">

12. 👁 watched, 1.1 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after type “a weather forecast” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after type “a weather forecast” into “Search files by meaning”">

14. 👁 watched, 3.2 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3.2 s after type “a weather forecast” into “Search files by meaning”">

15. 👁 watched, 4 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 4 s after type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: type “a weather forecast” into “Search files by meaning”

<img src="final.png" width="512" alt="a recording is found by what is said in it: the final screen">
