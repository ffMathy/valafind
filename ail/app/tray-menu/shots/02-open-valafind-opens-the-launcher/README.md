# TrayMenu · Open Valafind opens the launcher

✅ **Holds.** With the launcher closed, the tray menu showed "Open Valafind"; after choosing it, the menu closed and the Valafind launcher window opened, showing the search field "Describe what you are looking for", "Best matches by meaning" and the status "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open Valafind opens the launcher
When the user chooses "Open Valafind" in the tray menu
Then the launcher opens
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: click “Right-click the next click”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Right-click the next click”">

4. after: click “Tray icon”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tray icon”">

5. after: wait 1.5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 1.5 s">

6. 👁 watched, 0.5 s after click “Open Valafind”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after click “Open Valafind”">

7. 👁 watched, 1 s after click “Open Valafind”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Open Valafind”">

8. 👁 watched, 1.5 s after click “Open Valafind”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after click “Open Valafind”">

9. 👁 watched, 2 s after click “Open Valafind”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Open Valafind”">

10. 👁 watched, 2.5 s after click “Open Valafind”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after click “Open Valafind”">

11. 👁 watched, 3 s after click “Open Valafind”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Open Valafind”">

**The screen it ended on**, after: click “Open Valafind”

<img src="final.png" width="512" alt="Open Valafind opens the launcher: the final screen">
