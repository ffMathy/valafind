# ChangeSettings · a shortcut that cannot be used keeps the window open with the reason

✅ **Holds.** After pressing Ctrl+Escape in the shortcut box and clicking Save, the settings window stayed open and says "Escape cannot be used as a global shortcut key." Tapping Ctrl+Alt+Space then opened the launcher, whose hint still names Ctrl+Alt+Space, with the settings window still open behind it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a shortcut that cannot be used keeps the window open with the reason
When the user presses Ctrl+Escape in the shortcut box and clicks "Save"
Then the window stays open and says "Escape cannot be used as a global shortcut key."
And Ctrl+Alt+Space still opens the launcher
```

**Test data**

- typed “ctrl+Escape” into “Keys to hold, such as ctrl+v”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Global shortcut”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Global shortcut”">

4. after: type “ctrl+Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “ctrl+Escape” into “Keys to hold, such as ctrl+v”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

6. after: click “Save”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Save”">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Tap”">

9. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Tap”">

10. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Tap”">

11. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Tap”">

12. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.5 s after click “Tap”">

13. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a shortcut that cannot be used keeps the window open with the reason: the final screen">
