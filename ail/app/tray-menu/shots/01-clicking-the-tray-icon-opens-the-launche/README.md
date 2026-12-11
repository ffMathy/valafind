# TrayMenu · clicking the tray icon opens the launcher

✅ **Holds.** I closed the launcher with its Close button and waited a second, so only the tray icon was left. Then I clicked "Tray icon" in the xfce4-panel once. The Valafind launcher window opened, with the "Describe what you are looking for" search box, the "Search your files by meaning" text, the file-type filters and "Up to date" at the bottom.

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

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: wait 1 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1 s">

4. 👁 watched, 0.6 s after wait 1.5 s<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.6 s after wait 1.5 s">

5. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after wait 1.5 s">

6. 👁 watched, 1.6 s after wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after wait 1.5 s">

7. 👁 watched, 2.1 s after wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after wait 1.5 s">

8. 👁 watched, 2.6 s after wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.6 s after wait 1.5 s">

9. 👁 watched, 3.1 s after wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after wait 1.5 s">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="clicking the tray icon opens the launcher: the final screen">
