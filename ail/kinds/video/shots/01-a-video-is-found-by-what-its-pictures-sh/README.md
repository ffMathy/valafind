# Video · a video is found by what its pictures show

✅ **Holds.** After searching "a red circle", the list "Best matches by meaning" shows VID_20240612.mp4 (the red circle video) first with 0.74, above VID_20240613.mp4 (the blue square video) with 0.66.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a video is found by what its pictures show
Given a 3-second video of a red circle and one of a blue square, without sound, with names that mean nothing
When the user searches for "a red circle"
Then the video of the red circle is listed above the other
```

**Test data**

- chose “Make a video” in “Tool to run”
- typed “Videos/VID_20240612.mp4” into “Path in the home folder, such as Videos…”
- typed “a red circle” into “What it holds: a red circle, a blue squ…”
- typed “Videos/VID_20240613.mp4” into “Path in the home folder, such as Videos…”
- typed “a blue square” into “What it holds: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- ~/Videos/VID_20240612.mp4: a 3-second silent video of a red circle
- ~/Videos/VID_20240613.mp4: a 3-second silent video of a blue square

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Make a video” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Make a video” in “Tool to run”">

3. after: type “Videos/VID_20240612.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Videos/VID_20240612.mp4” into “Path in the home folder, such as Videos…”">

4. after: type “a red circle” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “a red circle” into “What it holds: a red circle, a blue squ…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “Videos/VID_20240613.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Videos/VID_20240613.mp4” into “Path in the home folder, such as Videos…”">

8. after: type “a blue square” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “a blue square” into “What it holds: a red circle, a blue squ…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: wait 10 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 10 s">

**The screen it ended on**, after: type “a red circle” into “Search files by meaning”

<img src="final.png" width="512" alt="a video is found by what its pictures show: the final screen">
