# OpenLauncher · opened with the shortcut, it closes when the user clicks another window

✅ **Holds.** The launcher was reopened with Ctrl+Alt+Space while the Xmessage window was on screen, and I clicked that window. After a short wait the screen shows only "Another app: a window of another app" and the panel, with no "Valafind" window left, so the launcher closed.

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
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- another app's window (Xmessage) opened on the desktop beside the launcher

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Open another app's window” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Open another app's window” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: click “Another app: a window of another app”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Another app: a window of another app”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="opened with the shortcut, it closes when the user clicks another window: the final screen">
