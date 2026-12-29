# ChangeSettings · a shortcut that cannot be used keeps the window open with the reason

✅ **Holds.** With the shortcut box clicked and Ctrl+Escape tapped, the box read "Ctrl+Escape". After "Save" the settings window stayed open and says "Escape cannot be used as a global shortcut key." (still in the open Valafind Settings window's tree now). Ctrl+Alt+Space then opened the launcher, which is in front with its hint reading Ctrl+Alt+Space. Note for the reviewer: on an earlier try (step 2), Ctrl+Escape sent directly to the box without clicking it first closed the settings window before Save; the cause was not established, and it did not happen when the box was clicked and the keys were tapped.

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

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: press Control+Escape on “Global shortcut”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press Control+Escape on “Global shortcut”">

4. after: press Control+Alt+Space<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Control+Alt+Space">

5. after: click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Index status and preferences”">

6. after: click “Global shortcut”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Global shortcut”">

7. after: type “ctrl+Escape” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+Escape” into “Keys to hold, such as ctrl+v”">

8. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after click “Tap”">

9. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Tap”">

10. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Tap”">

11. 👁 watched, click “Save”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, click “Save”">

12. 👁 watched, 0.5 s after click “Save”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Save”">

13. 👁 watched, 1 s after click “Save”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Save”">

14. 👁 watched, 1.5 s after click “Save”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Save”">

15. 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

16. after: click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Tap”">

17. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.8 s after click “Tap”">

18. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.5 s after click “Tap”">

19. 👁 watched, 2.3 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.3 s after click “Tap”">

20. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="a shortcut that cannot be used keeps the window open with the reason: the final screen">
