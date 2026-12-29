# OpenLauncher · it appears centred across the screen, near the top

✅ **Holds.** After one press of Ctrl+Alt+Space the launcher appeared from x≈122 to x≈902 on the 1024-wide screen, so it is centred (122 px free on each side). Its top is at about 116 px; a fifth of the roughly 640 px high desktop is about 128 px, where the roughly 503 px high launcher would overlap the bottom panel at about 619 px, so it sits slightly higher and ends right at the panel, as the scenario allows.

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

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

4. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.6 s after click “Tap”">

5. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Tap”">

6. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.5 s after click “Tap”">

7. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="it appears centred across the screen, near the top: the final screen">
