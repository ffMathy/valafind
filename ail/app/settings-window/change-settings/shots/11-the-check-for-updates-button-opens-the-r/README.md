# ChangeSettings · the Check for updates button opens the releases page when this copy cannot update itself

✅ **Holds.** This copy cannot update itself (the settings say "Updates are turned off (VALAFIND_NO_UPDATE)"). After one click on "Check for updates", the desktop reports "Opened by the app: https://github.com/ffMathy/valafind/releases", which is the address of the project's releases page on GitHub, handed to the browser.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the Check for updates button opens the releases page when this copy cannot update itself
Given this copy cannot update itself, as a copy started from a build folder cannot
When the user clicks "Check for updates"
Then the browser opens the project's releases page on GitHub
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Page down”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Page down”">

4. 👁 watched, 1 s after click “Check for updates”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Check for updates”">

5. 👁 watched, 2 s after click “Check for updates”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after click “Check for updates”">

6. 👁 watched, 3 s after click “Check for updates”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Check for updates”">

7. 👁 watched, 4 s after click “Check for updates”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4 s after click “Check for updates”">

8. 👁 watched, 5 s after click “Check for updates”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 5 s after click “Check for updates”">

9. 👁 watched, 6 s after click “Check for updates”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6 s after click “Check for updates”">

10. 👁 watched, 7 s after click “Check for updates”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 7 s after click “Check for updates”">

11. 👁 watched, 8 s after click “Check for updates”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 8 s after click “Check for updates”">

**The screen it ended on**, after: click “Check for updates”

<img src="final.png" width="512" alt="the Check for updates button opens the releases page when this copy cannot update itself: the final screen">
