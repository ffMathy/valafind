# OpenLauncher · Ctrl+Alt+Space closes it again

✅ **Holds.** Ctrl+Alt+Space opened the Valafind launcher, which is the Given; the previous step's screen shows it. Pressing Ctrl+Alt+Space again (the status reads "Tapped ctrl+alt+space") left no Valafind window on screen: the desktop shows only the xfce4-panel with its tray icon, so the launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Alt+Space closes it again
Given the launcher was opened with Ctrl+Alt+Space
When the user presses Ctrl+Alt+Space
Then the launcher closes
```

**Test data**

- typed “escape” into “Keys to hold, such as ctrl+v”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “escape” into “Keys to hold, such as ctrl+v”">

3. after: click “Tap”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tap”">

4. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Alt+Space closes it again: the final screen">
