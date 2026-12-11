# AppShell · the first start shows the launcher, then the shortcut hides and shows it

❌ **Does not hold.** After the second tap of ctrl+alt+space (the status says "Tapped ctrl+alt+space"), the screen stayed an empty black desktop with no launcher, at 0.5, 1, 1.5 and 2.1 s after the tap and on the screen now. The scenario says "the launcher is shown again". The desktop never showed a tray either, so "the tray holds Valafind's icon" and "the icon stays in the tray" could not be confirmed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first start shows the launcher, then the shortcut hides and shows it
Given Valafind starts for the first time, with no settings saved
Then the launcher is shown with the search box "Search files by meaning", and the tray holds Valafind's icon
When the user presses Ctrl+Alt+Space
Then the launcher is gone and the icon stays in the tray
When the user presses Ctrl+Alt+Space again
Then the launcher is shown again
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

3. after: click “Tap”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tap”">

4. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.5 s after click “Tap”">

5. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Tap”">

6. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.5 s after click “Tap”">

7. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the first start shows the launcher, then the shortcut hides and shows it: the final screen">
