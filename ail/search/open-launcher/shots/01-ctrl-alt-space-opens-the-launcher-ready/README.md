# OpenLauncher · Ctrl+Alt+Space opens the launcher, ready to type into

✅ **Holds.** With the launcher closed (Esc), tapping Ctrl+Alt+Space brought up the window "Window: Valafind". The next key, "l", landed in its "Search files by meaning" box, which now shows "l" with the caret after it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Alt+Space opens the launcher, ready to type into
Given the launcher is closed
When the user presses Ctrl+Alt+Space
Then a window titled "Valafind" appears, and what the user types next goes into its search box
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “l” into “Keys to hold, such as ctrl+v”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

3. after: click “Close”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Close”">

4. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. after: type “l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “l” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="Ctrl+Alt+Space opens the launcher, ready to type into: the final screen">
