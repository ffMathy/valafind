# TrayMenu · Settings… opens the settings, and only once

✅ **Holds.** After the first "Settings…" the "Valafind Settings" window opened. After choosing "Settings…" again from the tray menu, the desktop still has exactly one "Window: Valafind Settings" region, shown in front with its shortcut, folders and limits. No second settings window opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Settings… opens the settings, and only once
When the user chooses "Settings…" in the tray menu
Then the settings window opens
When the user chooses "Settings…" again
Then the same window comes forward and no second one opens
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Right-click the next click”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Right-click the next click”">

3. after: click “Tray icon”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tray icon”">

4. after: click “Settings...”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Settings...”">

5. after: click “Right-click the next click”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Right-click the next click”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: click “Settings...”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Settings...”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Settings… opens the settings, and only once: the final screen">
