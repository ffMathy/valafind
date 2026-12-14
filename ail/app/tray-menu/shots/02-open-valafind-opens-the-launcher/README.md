# TrayMenu · Open Valafind opens the launcher

✅ **Holds.** I closed the launcher, right-clicked the tray icon and chose "Open Valafind" (screen 1 shows the menu with it highlighted). Within a second the Valafind launcher window opened, with the search box "Describe what you are looking for", the "Search your files by meaning" panel and the type filters.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open Valafind opens the launcher
When the user chooses "Open Valafind" in the tray menu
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

3. after: click “Right-click the next click”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Right-click the next click”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. 👁 watched, 0.5 s after click “Open Valafind”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Open Valafind”">

6. 👁 watched, 1 s after click “Open Valafind”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Open Valafind”">

7. 👁 watched, 1.5 s after click “Open Valafind”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Open Valafind”">

8. 👁 watched, 2 s after click “Open Valafind”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Open Valafind”">

**The screen it ended on**, after: click “Open Valafind”

<img src="final.png" width="512" alt="Open Valafind opens the launcher: the final screen">
