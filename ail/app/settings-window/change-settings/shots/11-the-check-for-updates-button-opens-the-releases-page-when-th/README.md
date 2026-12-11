# ChangeSettings · the Check for updates button opens the releases page when this copy cannot update itself

✅ **Holds.** Settings say "Updates are turned off (VALAFIND_NO_UPDATE)", so this copy cannot update itself. After clicking "Check for updates", the desktop's status bar showed "Opened by the app: https://github.com/ffMathy/valafind/releases", the project's releases page on GitHub.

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

**Steps** (8)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: wait 1.5 s<br>
   <img src="step-02.png" width="320" alt="step 2: before: wait 1.5 s">

3. before: click “Line down”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Line down”">

4. before: click “Check for updates”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Check for updates”">

5. 👁 watched, 1 s after click “Check for updates”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after click “Check for updates”">

6. 👁 watched, 2 s after click “Check for updates”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after click “Check for updates”">

7. 👁 watched, 3 s after click “Check for updates”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after click “Check for updates”">

8. 👁 watched, 4 s after click “Check for updates”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 4 s after click “Check for updates”">

**The screen it ended on**

<img src="final.png" width="480" alt="the Check for updates button opens the releases page when this copy cannot update itself: the final screen">
