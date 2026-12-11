# TrayMenu · Check for updates… opens the releases page when this copy cannot update itself

✅ **Holds.** After choosing "Check for updates…" in the tray menu, the desktop reports "Opened by the app: https://github.com/ffMathy/valafind/releases". That is the project's releases page on GitHub, so this copy, run as a build that cannot update itself, sent the user there. Over the 4 s watched, no settings window opened: only the launcher window and the panel are on the desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Check for updates… opens the releases page when this copy cannot update itself
Given this copy cannot update itself, as a copy started from a build folder cannot
When the user chooses "Check for updates…"
Then the browser opens the project's releases page on GitHub
And the settings window does not open
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: click “Window: xfce4-panel”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Window: xfce4-panel”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. 👁 watched, 1.1 s after click “Check for updates...”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Check for updates...”">

6. 👁 watched, 2.1 s after click “Check for updates...”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after click “Check for updates...”">

7. 👁 watched, 3 s after click “Check for updates...”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Check for updates...”">

8. 👁 watched, 4 s after click “Check for updates...”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Check for updates...”">

**The screen it ended on**, after: click “Check for updates...”

<img src="final.png" width="512" alt="Check for updates… opens the releases page when this copy cannot update itself: the final screen">
