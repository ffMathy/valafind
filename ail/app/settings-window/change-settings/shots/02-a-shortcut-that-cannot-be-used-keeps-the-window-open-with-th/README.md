# ChangeSettings · a shortcut that cannot be used keeps the window open with the reason

✅ **Holds.** I pressed Ctrl+Escape in the shortcut box and clicked "Save". The Valafind Settings window stayed open, its box reads "Ctrl+Escape", and it says "Escape cannot be used as a global shortcut key." I then tapped Ctrl+Alt+Space and, about 1 s later, the Valafind launcher window appeared with its search box and the hint "Ctrl+Alt+Space", so the old shortcut still opens the launcher.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a shortcut that cannot be used keeps the window open with the reason
When the user presses Ctrl+Escape in the shortcut box and clicks "Save"
Then the window stays open and says "Escape cannot be used as a global shortcut key."
And Ctrl+Alt+Space still opens the launcher
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: press Control+Escape on “Global shortcut”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press Control+Escape on “Global shortcut”">

4. after: click “Global shortcut”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Global shortcut”">

5. after: click “Save”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Save”">

6. after: wait 1.5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 1.5 s">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Tap”">

9. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Tap”">

10. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Tap”">

11. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Tap”">

12. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a shortcut that cannot be used keeps the window open with the reason: the final screen">
