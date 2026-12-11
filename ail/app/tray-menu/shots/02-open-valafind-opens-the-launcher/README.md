# TrayMenu · Open Valafind opens the launcher

✅ **Holds.** I closed the launcher, right-clicked the tray icon and chose "Open Valafind". The launcher window "Window: Valafind" now shows again, with the search box "Describe what you are looking for" and the Ctrl+Alt+Space hint.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open Valafind opens the launcher
When the user chooses "Open Valafind" in the tray menu
Then the launcher opens
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: click “Right-click the next click”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Right-click the next click”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: click “Open Valafind”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Open Valafind”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Open Valafind opens the launcher: the final screen">
