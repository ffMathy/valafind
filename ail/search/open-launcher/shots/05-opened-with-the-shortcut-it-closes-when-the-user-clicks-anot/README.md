# OpenLauncher · opened with the shortcut, it closes when the user clicks another window

✅ **Holds.** I closed the launcher with Esc, then opened it again with Ctrl+Alt+Space (Tap) while the 'Shopping list' window was on screen. After I clicked the Shopping list window, the Valafind window disappeared: the desktop's accessibility tree lists only the Xmessage window and the xfce4-panel. It stayed closed across the screens watched over 1.5 s.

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
- another app's window (xmessage) saying "Shopping list: a window of another app"

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Open another app's window” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Open another app's window” in “Tool to run”">

2. before: type “Shopping list” into “What it says, such as Shopping list”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Shopping list” into “What it says, such as Shopping list”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: press Escape on “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: press Escape on “Search files by meaning”">

5. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

6. before: click “Tap”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Tap”">

7. before: click “Shopping list: a window of another app”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Shopping list: a window of another app”">

8. 👁 watched, 0.5 s after click “Shopping list: a window of another app”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 0.5 s after click “Shopping list: a window of another app”">

9. 👁 watched, 1 s after click “Shopping list: a window of another app”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1 s after click “Shopping list: a window of another app”">

10. 👁 watched, 1.5 s after click “Shopping list: a window of another app”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.5 s after click “Shopping list: a window of another app”">

**The screen it ended on**

<img src="final.png" width="480" alt="opened with the shortcut, it closes when the user clicks another window: the final screen">
