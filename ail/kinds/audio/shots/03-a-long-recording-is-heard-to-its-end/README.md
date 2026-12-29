# Audio · a long recording is heard to its end

✅ **Holds.** After searching "a weather forecast", "Best matches by meaning" lists rec-0417.wav (150 seconds of silence, then the forecast) first with 0.75, above rec-0932.wav (the steady tone) with 0.58. The footer read "Up to date" before the search was typed.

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
- typed “Music/rec-0417.wav” into “Path in the home folder, such as Music/…”
- typed “150 seconds of silence, then the foreca…” into “What it holds: a steady tone, the forec…”
- typed “Music/rec-0932.wav” into “Path in the home folder, such as Music/…”
- typed “a steady tone” into “What it holds: a steady tone, the forec…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Music/rec-0417.wav: a WAV recording of 150 seconds of silence, then the spoken weather forecast (4.8 MB)
- ~/Music/rec-0932.wav: a WAV recording of 5 seconds of a steady 440 Hz tone

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a recording” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a recording” in “Tool to run”">

3. after: type “Music/rec-0417.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Music/rec-0417.wav” into “Path in the home folder, such as Music/…”">

4. after: type “150 seconds of silence, then the foreca…” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “150 seconds of silence, then the foreca…” into “What it holds: a steady tone, the forec…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Music/rec-0932.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Music/rec-0932.wav” into “Path in the home folder, such as Music/…”">

7. after: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “a steady tone” into “What it holds: a steady tone, the forec…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: wait 5 s

<img src="final.png" width="512" alt="a long recording is heard to its end: the final screen">
