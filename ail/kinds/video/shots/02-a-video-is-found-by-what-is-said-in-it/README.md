# Video · a video is found by what is said in it

✅ **Holds.** Searching "a weather forecast" lists VID_20240612_a.mp4 (the black video with the forecast read out) first with 0.77, above VID_20240612_b.mp4 (the black video with a steady tone) at 0.63.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a video is found by what is said in it
Given a black video in which a weather forecast is read out, and a black video with a steady tone
When the user searches for "a weather forecast"
Then the video with the forecast is listed above the other
```

**Test data**

- chose “Make a video” in “Tool to run”
- typed “Videos/VID_20240612_a.mp4” into “Path in the home folder, such as Videos…”
- typed “black with the forecast read out” into “What it holds: a red circle, a blue squ…”
- typed “Videos/VID_20240612_b.mp4” into “Path in the home folder, such as Videos…”
- typed “black with a steady tone” into “What it holds: a red circle, a blue squ…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Videos/VID_20240612_a.mp4: a black video with a weather forecast read out
- ~/Videos/VID_20240612_b.mp4: a black video with a steady 440 Hz tone

**Steps** (13)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a video” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a video” in “Tool to run”">

2. before: type “Videos/VID_20240612_a.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Videos/VID_20240612_a.mp4” into “Path in the home folder, such as Videos…”">

3. before: type “black with the forecast read out” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “black with the forecast read out” into “What it holds: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Videos/VID_20240612_b.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Videos/VID_20240612_b.mp4” into “Path in the home folder, such as Videos…”">

6. before: type “black with a steady tone” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “black with a steady tone” into “What it holds: a red circle, a blue squ…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 3 s">

9. before: wait 10 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 10 s">

10. before: wait 15 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 15 s">

11. before: wait 20 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 20 s">

12. before: wait 30 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 30 s">

13. before: wait 2 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a video is found by what is said in it: the final screen">
