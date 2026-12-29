# OpenLauncher · opened with the shortcut, it closes when the user clicks another window

✅ **Holds.** With the launcher opened by Ctrl+Alt+Space and the "Shopping list" window on screen, one click on the "Shopping list" window closed the launcher: it is gone from the screen, and only the "Shopping list" window remains, now active.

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
- typed “Shopping list” into “What it says, such as Shopping list”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- another app's window saying "Shopping list: a window of another app", opened with the desktop tools

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Open another app's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Open another app's window” in “Tool to run”">

3. after: type “Shopping list” into “What it says, such as Shopping list”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Shopping list” into “What it says, such as Shopping list”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: press Escape on “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Escape on “Search files by meaning”">

6. after: click “Close”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Close”">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Tap”">

9. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tap”">

10. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Tap”">

11. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Tap”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. 👁 watched, 0.5 s after click “Shopping list: a window of another app”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Shopping list: a window of another app”">

14. 👁 watched, 1 s after click “Shopping list: a window of another app”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Shopping list: a window of another app”">

15. 👁 watched, 1.5 s after click “Shopping list: a window of another app”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Shopping list: a window of another app”">

16. 👁 watched, 2 s after click “Shopping list: a window of another app”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after click “Shopping list: a window of another app”">

**The screen it ended on**, after: click “Shopping list: a window of another app”

<img src="final.png" width="512" alt="opened with the shortcut, it closes when the user clicks another window: the final screen">
