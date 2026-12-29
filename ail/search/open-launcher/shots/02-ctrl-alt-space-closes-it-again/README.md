# OpenLauncher · Ctrl+Alt+Space closes it again

✅ **Holds.** After the launcher was opened with a first tap of Ctrl+Alt+Space, the second tap closed it: the desktop is empty from 0.5 s after the tap until now, and the tree lists only the xfce4-panel window, with no window titled "Valafind". The status says "Tapped ctrl+alt+space".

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

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

4. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.5 s after click “Tap”">

5. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Tap”">

6. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.5 s after click “Tap”">

7. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Tap”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

9. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after click “Tap”">

10. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Tap”">

11. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after click “Tap”">

12. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Alt+Space closes it again: the final screen">
