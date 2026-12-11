# ChangeSettings · Reset puts the default shortcut back

✅ **Holds.** After pressing Ctrl+Alt+K the shortcut box read "Ctrl+Alt+K". After clicking "Reset" the Global shortcut box reads "Ctrl+Alt+Space" again, matching the default line "Default: Ctrl+Alt+Space".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Reset puts the default shortcut back
Given the user pressed Ctrl+Alt+K in the shortcut box
When the user clicks "Reset"
Then the box reads "Ctrl+Alt+Space" again
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

4. after: click “Global shortcut”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Global shortcut”">

5. after: press Control+Alt+k on “Global shortcut”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Control+Alt+k on “Global shortcut”">

**The screen it ended on**, after: click “Reset”

<img src="final.png" width="512" alt="Reset puts the default shortcut back: the final screen">
