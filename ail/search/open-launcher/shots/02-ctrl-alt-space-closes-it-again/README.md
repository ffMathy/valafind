# OpenLauncher · Ctrl+Alt+Space closes it again

✅ **Holds.** With the launcher opened by Ctrl+Alt+Space, pressing Ctrl+Alt+Space once more closed it: from 0.5 s after the press until now the desktop is empty, and the page lists only the xfce4-panel window with its tray icon, no "Valafind" window.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Alt+Space closes it again
Given the launcher was opened with Ctrl+Alt+Space
When the user presses Ctrl+Alt+Space
Then the launcher closes
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

4. after: click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tap”">

5. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Tap”">

6. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Tap”">

7. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Tap”">

8. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Alt+Space closes it again: the final screen">
