# Video · a video is found by what is said in it

✅ **Holds.** After searching "a weather forecast", the results list clip_a1.mp4 (black video with the forecast read out) first with 0.77, above clip_b2.mp4 (black video with a steady tone) at 0.63.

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
- typed “Videos/clip_a1.mp4” into “Path in the home folder, such as Videos…”
- typed “black with the forecast read out” into “What it holds: a red circle, a blue squ…”
- typed “Videos/clip_b2.mp4” into “Path in the home folder, such as Videos…”
- typed “black with a steady tone” into “What it holds: a red circle, a blue squ…”
- typed “a weather forecast” into “Search files by meaning”
- ~/Videos/clip_a1.mp4: a black video with a weather forecast read out
- ~/Videos/clip_b2.mp4: a black video with a steady 440 Hz tone

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a video” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a video” in “Tool to run”">

3. after: type “Videos/clip_a1.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Videos/clip_a1.mp4” into “Path in the home folder, such as Videos…”">

4. after: type “black with the forecast read out” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “black with the forecast read out” into “What it holds: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Videos/clip_b2.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Videos/clip_b2.mp4” into “Path in the home folder, such as Videos…”">

7. after: type “black with a steady tone” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “black with a steady tone” into “What it holds: a red circle, a blue squ…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

10. after: wait 10 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 10 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: type “a weather forecast” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “a weather forecast” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a video is found by what is said in it: the final screen">
