# Audio · MP3 and FLAC recordings are read too

✅ **Holds.** Searching "a weather forecast" shows 3 results: rec_0822.flac (0.76), rec_0417.mp3 (0.76), then rec_0593.wav (0.58). Both forecast recordings are listed above the steady-tone WAV. The footer reads "Up to date".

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
- typed “Music/rec_0822.flac” into “Path in the home folder, such as Music/…”
- typed “Music/rec_0593.wav” into “Path in the home folder, such as Music/…”
- typed “a steady tone” into “What it holds: a steady tone, the forec…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Music/rec_0417.mp3: the forecast, as MP3
- ~/Music/rec_0822.flac: the forecast, as FLAC
- ~/Music/rec_0593.wav: 5 seconds of a steady 440 Hz tone

**Steps** (14)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a recording” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a recording” in “Tool to run”">

2. before: type “Music/rec_0417.mp3” into “Path in the home folder, such as Music/…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Music/rec_0417.mp3” into “Path in the home folder, such as Music/…”">

3. before: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “the forecast” into “What it holds: a steady tone, the forec…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Music/rec_0822.flac” into “Path in the home folder, such as Music/…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Music/rec_0822.flac” into “Path in the home folder, such as Music/…”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 2 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 2 s">

8. before: type “Music/rec_0593.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Music/rec_0593.wav” into “Path in the home folder, such as Music/…”">

9. before: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “a steady tone” into “What it holds: a steady tone, the forec…”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

12. before: wait 5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 5 s">

13. before: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “a weather forecast” into “Search files by meaning”">

14. before: wait 2 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="MP3 and FLAC recordings are read too: the final screen">
