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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: wait 0.8 s<br>
   <img src="step-01.png" width="320" alt="step 1: before: wait 0.8 s">

2. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

3. before: click “Tap”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Tap”">

4. before: wait 1 s<br>
   <img src="step-04.png" width="320" alt="step 4: before: wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="it appears centred across the screen, near the top: the final screen">
