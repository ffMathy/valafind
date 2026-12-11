# Video · a video is found by what its pictures show

✅ **Holds.** Searching "a red circle" lists qx7k2.mp4, the red circle video, first at 0.74. zp4m9.mp4, the blue square video, comes below it at 0.66.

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
- typed “Videos/qx7k2.mp4” into “Path in the home folder, such as Videos…”
- typed “a red circle” into “What it holds: a red circle, a blue squ…”
- typed “Videos/zp4m9.mp4” into “Path in the home folder, such as Videos…”
- typed “a blue square” into “What it holds: a red circle, a blue squ…”
- typed “a red circle” into “Search files by meaning”
- ~/Videos/qx7k2.mp4: a 3-second silent video of a red circle
- ~/Videos/zp4m9.mp4: a 3-second silent video of a blue square

**Steps** (11)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a video” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a video” in “Tool to run”">

2. before: type “Videos/qx7k2.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Videos/qx7k2.mp4” into “Path in the home folder, such as Videos…”">

3. before: type “a red circle” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “a red circle” into “What it holds: a red circle, a blue squ…”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “Videos/zp4m9.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Videos/zp4m9.mp4” into “Path in the home folder, such as Videos…”">

6. before: type “a blue square” into “What it holds: a red circle, a blue squ…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “a blue square” into “What it holds: a red circle, a blue squ…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 5 s">

9. before: wait 15 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 15 s">

10. before: wait 15 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 15 s">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a video is found by what its pictures show: the final screen">
