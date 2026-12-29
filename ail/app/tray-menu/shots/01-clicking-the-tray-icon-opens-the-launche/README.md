# TrayMenu · clicking the tray icon opens the launcher

✅ **Holds.** With the launcher closed, the desktop showed only the panel with Valafind's magnifier icon in the tray. After one click on the icon, the launcher opened: the "Window: Valafind" region is shown with its focused search field "Describe what you are looking for", the "Best matches by meaning" heading, the filter buttons and "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: clicking the tray icon opens the launcher
Given Valafind runs and its icon is in the tray
When the user clicks the icon
Then the launcher opens
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Tray icon”">

4. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Tray icon”">

5. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Tray icon”">

6. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Tray icon”">

7. 👁 watched, 2.6 s after click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.6 s after click “Tray icon”">

8. 👁 watched, 3 s after click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Tray icon”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="clicking the tray icon opens the launcher: the final screen">
