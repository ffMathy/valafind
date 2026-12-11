# TrayMenu · Open Valafind opens the launcher

✅ **Holds.** With the launcher closed, I right-clicked the tray icon and chose "Open Valafind" once. The launcher window "Window: Valafind" is now on screen with its search box "Describe what you are looking for" and the "Search your files by meaning" intro, so the launcher opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open Valafind opens the launcher
When the user chooses "Open Valafind" in the tray menu
Then the launcher opens
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: wait 1 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1 s">

4. after: click “Right-click the next click”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Right-click the next click”">

5. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 3 s">

8. after: click “Tray icon”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tray icon”">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. after: click “Close”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Close”">

12. after: wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1.5 s">

13. after: click “Right-click the next click”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Right-click the next click”">

14. after: click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tray icon”">

15. after: wait 1.5 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 1.5 s">

**The screen it ended on**, after: wait 2.5 s

<img src="final.png" width="512" alt="Open Valafind opens the launcher: the final screen">
