# OpenLauncher · it appears centred across the screen, near the top

✅ **Holds.** After tapping Ctrl+Alt+Space the Valafind window appeared. It spans x≈122–902 on the 1024-wide screen, so its centre (512) is in the middle from left to right. Its top is at y≈116, about a fifth of the ~620-high desktop (≈124), a little higher so the window fits.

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

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="it appears centred across the screen, near the top: the final screen">
