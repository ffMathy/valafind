# OpenLauncher · it appears centred across the screen, near the top

✅ **Holds.** After tapping Ctrl+Alt+Space, the "Valafind" window spans x≈122–902 on the 1024-wide desktop. Its centre is about 512, so it is centred left to right. Its top is at y≈116 on a desktop about 620 tall, where a fifth is about 124. The window is about 503 tall, so at 124 it would overrun the bottom edge (124+503 &gt; 620). It is placed just high enough to fit, which matches "about a fifth, or higher when it would not fit".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: it appears centred across the screen, near the top
When the user presses Ctrl+Alt+Space
Then the launcher is centred from left to right on the screen with the pointer
And its top is at about a fifth of the screen's height, or higher when it would not fit
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: wait 0.8 s<br>
   <img src="step-02.png" width="512" alt="step 2: after: wait 0.8 s">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

4. after: click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tap”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="it appears centred across the screen, near the top: the final screen">
