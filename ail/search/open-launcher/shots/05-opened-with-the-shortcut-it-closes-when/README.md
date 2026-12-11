# OpenLauncher · opened with the shortcut, it closes when the user clicks another window

✅ **Holds.** After Ctrl+Alt+Space was tapped, the Valafind launcher was showing next to the "Another app" window. I clicked the other window: 1.1 s after the click the launcher was still there, and from 1.6 s on it was gone. Only the "Another app" window remains on the desktop. The launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: opened with the shortcut, it closes when the user clicks another window
Given the launcher was opened with Ctrl+Alt+Space and another window is on screen
When the user clicks the other window
Then the launcher closes
```

**Test data**

- chose “Open another app's window” in “Tool to run”
- typed “Escape” into “Keys to hold, such as ctrl+v”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Open another app's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Open another app's window” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Escape” into “Keys to hold, such as ctrl+v”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

6. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Tap”">

9. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tap”">

10. 👁 watched, click “Another app: a window of another app”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Another app: a window of another app”">

11. 👁 watched, 0.6 s after click “Another app: a window of another app”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.6 s after click “Another app: a window of another app”">

12. 👁 watched, 1.1 s after click “Another app: a window of another app”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Another app: a window of another app”">

13. 👁 watched, 1.6 s after click “Another app: a window of another app”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Another app: a window of another app”">

14. 👁 watched, 2.1 s after click “Another app: a window of another app”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after click “Another app: a window of another app”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="opened with the shortcut, it closes when the user clicks another window: the final screen">
