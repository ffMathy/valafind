# OpenLauncher · Ctrl+Alt+Space opens the launcher, ready to type into

✅ **Holds.** After one Ctrl+Alt+Space tap with the launcher closed, a window titled "Valafind" appeared. The next key tapped on the desktop, "l", shows in its "Search files by meaning" box (value "l"), without clicking into the app.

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

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: press Escape on “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: press Escape on “Search files by meaning”">

2. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

3. before: click “Tap”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Tap”">

4. before: wait 1.5 s<br>
   <img src="step-04.png" width="320" alt="step 4: before: wait 1.5 s">

5. before: type “l” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “l” into “Keys to hold, such as ctrl+v”">

6. before: click “Tap”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Tap”">

7. before: wait 1 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Ctrl+Alt+Space opens the launcher, ready to type into: the final screen">
