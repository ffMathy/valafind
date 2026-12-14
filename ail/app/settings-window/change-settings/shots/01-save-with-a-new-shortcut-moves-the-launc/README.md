# ChangeSettings · Save with a new shortcut moves the launcher to the new keys

✅ **Holds.** After Ctrl+Alt+K was pressed in the shortcut box and "Save" was clicked, the settings window closed. Tapping Ctrl+Alt+K then opened the launcher, and its hint named Ctrl+Alt+K. After closing it, tapping Ctrl+Alt+Space left the screen empty in every watched screen for 2.6 s: the launcher did not open.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Save with a new shortcut moves the launcher to the new keys
Given the shortcut is Ctrl+Alt+Space
When the user clicks the shortcut box, presses Ctrl+Alt+K and clicks "Save"
Then the window closes
And Ctrl+Alt+K opens the launcher, whose hint now names Ctrl+Alt+K
And Ctrl+Alt+Space no longer opens it
```

**Test data**

- typed “ctrl+alt+k” into “Keys to hold, such as ctrl+v”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Index status and preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Index status and preferences”">

4. after: click “Global shortcut”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Global shortcut”">

5. after: press Control+Alt+K on “Global shortcut”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Control+Alt+K on “Global shortcut”">

6. after: click “Save”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Save”">

7. after: type “ctrl+alt+k” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+k” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Tap”">

9. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tap”">

10. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Tap”">

11. 👁 watched, click “Close”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, click “Close”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

14. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Tap”">

15. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Tap”">

16. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Tap”">

17. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Tap”">

18. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.6 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Save with a new shortcut moves the launcher to the new keys: the final screen">
