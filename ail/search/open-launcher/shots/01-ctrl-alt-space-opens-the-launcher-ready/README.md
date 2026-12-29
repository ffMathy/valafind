# OpenLauncher · Ctrl+Alt+Space opens the launcher, ready to type into

✅ **Holds.** With the launcher closed, pressing Ctrl+Alt+Space made the window titled "Valafind" appear. The letter "l", typed next without clicking anything in the launcher, went into its search box: "Search files by meaning" shows "l", and the launcher searched for it ("0 results · 295 ms").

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

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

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

8. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.5 s after click “Tap”">

9. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after click “Tap”">

10. after: click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Tap”">

11. after: type “l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “l” into “Keys to hold, such as ctrl+v”">

12. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after click “Tap”">

13. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after click “Tap”">

14. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after click “Tap”">

15. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Alt+Space opens the launcher, ready to type into: the final screen">
