# AppShell · the first start shows the launcher, then the shortcut hides and shows it

✅ **Holds.** 1. At the first start, with no settings saved, the launcher was shown with the search box "Search files by meaning", and the tray (xfce4-panel) held Valafind's icon.
2. After the first Ctrl+Alt+Space the launcher was gone and the icon stayed in the tray.
3. After the second Ctrl+Alt+Space the launcher is shown again: the window "Valafind" has the textbox "Search files by meaning" and the welcome text. It appeared a little more than 2 s after the press; the scenario sets no time limit.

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

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

2. before: click “Tap”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Tap”">

3. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-03.png" width="320" alt="step 3: 👁 watched, 0.5 s after click “Tap”">

4. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-04.png" width="320" alt="step 4: 👁 watched, 1 s after click “Tap”">

5. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.5 s after click “Tap”">

6. 👁 watched, click “Tap”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, click “Tap”">

7. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 0.5 s after click “Tap”">

8. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1 s after click “Tap”">

9. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1.5 s after click “Tap”">

10. 👁 watched, wait 2 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the first start shows the launcher, then the shortcut hides and shows it: the final screen">
