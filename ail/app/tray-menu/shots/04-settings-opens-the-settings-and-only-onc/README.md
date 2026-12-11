# TrayMenu · Settings… opens the settings, and only once

✅ **Holds.** Choosing "Settings…" in the tray menu opened the "Valafind Settings" window. After choosing "Settings…" again from a second right-click on the tray icon, the desktop still shows exactly one "Window: Valafind Settings" region, in front with its shortcut, folders and limits. No second settings window opened.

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

- chose “Restart Valafind (also without the mode…” in “Tool to run”

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: scroll to “Window: xfce4-panel”<br>
   <img src="step-02.png" width="512" alt="step 2: after: scroll to “Window: xfce4-panel”">

3. after: click “Right-click the next click”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Right-click the next click”">

4. after: click “Right-click the next click”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Right-click the next click”">

5. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 3 s">

8. after: click “Right-click the next click”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Right-click the next click”">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 2 s">

12. after: click “Right-click the next click”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Right-click the next click”">

13. after: click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tray icon”">

14. after: wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1.5 s">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="Settings… opens the settings, and only once: the final screen">
