# Audio · MP3 and FLAC recordings are read too

✅ **Holds.** Searching "a weather forecast" lists rec_0582.flac (FLAC forecast, 0.76) and rec_0417.mp3 (MP3 forecast, 0.76) above rec_0913.wav (the steady tone, 0.58). The footer reads "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: MP3 and FLAC recordings are read too
Given the same forecast saved as MP3 and as FLAC, and a WAV of a steady tone
When the user searches for "a weather forecast"
Then both forecasts are listed above the tone
```

**Test data**

- chose “Make a recording” in “Tool to run”
- typed “Music/rec_0417.mp3” into “Path in the home folder, such as Music/…”
- typed “the forecast” into “What it holds: a steady tone, the forec…”
- typed “Music/rec_0582.flac” into “Path in the home folder, such as Music/…”
- typed “Music/rec_0913.wav” into “Path in the home folder, such as Music/…”
- typed “a steady tone” into “What it holds: a steady tone, the forec…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Music/rec_0417.mp3: an MP3 recording of the forecast
- ~/Music/rec_0582.flac: a FLAC recording of the forecast
- ~/Music/rec_0913.wav: a WAV of a steady 440 Hz tone, 5 seconds

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a recording” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a recording” in “Tool to run”">

3. after: type “Music/rec_0417.mp3” into “Path in the home folder, such as Music/…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Music/rec_0417.mp3” into “Path in the home folder, such as Music/…”">

4. after: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “the forecast” into “What it holds: a steady tone, the forec…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Music/rec_0582.flac” into “Path in the home folder, such as Music/…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Music/rec_0582.flac” into “Path in the home folder, such as Music/…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: type “Music/rec_0913.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Music/rec_0913.wav” into “Path in the home folder, such as Music/…”">

10. after: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “a steady tone” into “What it holds: a steady tone, the forec…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 3 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 3 s">

13. after: wait 5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 5 s">

14. after: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="MP3 and FLAC recordings are read too: the final screen">
