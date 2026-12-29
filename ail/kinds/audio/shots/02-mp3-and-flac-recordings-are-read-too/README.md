# Audio · MP3 and FLAC recordings are read too

✅ **Holds.** After searching "a weather forecast", the results list rec-0522.flac (0.76) and rec-0417.mp3 (0.76), the two forecast recordings, above rec-0388.wav (0.58), the steady tone.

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
- typed “Music/rec-0417.mp3” into “Path in the home folder, such as Music/…”
- typed “the forecast” into “What it holds: a steady tone, the forec…”
- typed “Music/rec-0522.flac” into “Path in the home folder, such as Music/…”
- typed “Music/rec-0388.wav” into “Path in the home folder, such as Music/…”
- typed “a steady tone” into “What it holds: a steady tone, the forec…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Music/rec-0417.mp3: a recording of the weather forecast, as MP3
- ~/Music/rec-0522.flac: the same forecast, as FLAC
- ~/Music/rec-0388.wav: 5 seconds of a steady 440 Hz tone, as WAV

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a recording” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a recording” in “Tool to run”">

3. after: type “Music/rec-0417.mp3” into “Path in the home folder, such as Music/…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Music/rec-0417.mp3” into “Path in the home folder, such as Music/…”">

4. after: type “the forecast” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “the forecast” into “What it holds: a steady tone, the forec…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Music/rec-0522.flac” into “Path in the home folder, such as Music/…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Music/rec-0522.flac” into “Path in the home folder, such as Music/…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Music/rec-0388.wav” into “Path in the home folder, such as Music/…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Music/rec-0388.wav” into “Path in the home folder, such as Music/…”">

9. after: type “a steady tone” into “What it holds: a steady tone, the forec…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “a steady tone” into “What it holds: a steady tone, the forec…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: click “Index status and preferences”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Index status and preferences”">

12. after: click “Cancel”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Cancel”">

13. after: click “Cancel”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Cancel”">

14. after: click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tray icon”">

15. after: wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1.5 s">

16. 👁 watched, 1 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after type “a weather forecast” into “Search files by meaning”">

17. 👁 watched, 2.1 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after type “a weather forecast” into “Search files by meaning”">

18. 👁 watched, 3.1 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3.1 s after type “a weather forecast” into “Search files by meaning”">

19. 👁 watched, 4.1 s after type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4.1 s after type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: type “a weather forecast” into “Search files by meaning”

<img src="final.png" width="512" alt="MP3 and FLAC recordings are read too: the final screen">
