# ChangeSettings · Esc forgets a changed limit

✅ **Holds.** Maximum CPU was moved two steps up from 30% to 40% and Esc pressed: the settings window closed, leaving only the panel. With the settings open again, Maximum CPU reads "30%" and its slider is at 30.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Esc forgets a changed limit
When the user moves Maximum CPU two steps up, to 40%, and presses Esc
Then the window closes
And when the settings open again, Maximum CPU reads 30%
```

**Test data**

- Maximum CPU moved from 30% to 40% in the settings window, not saved (dismissed with Esc)

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press ArrowRight on “Maximum CPU percent”">

4. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum CPU percent”">

5. after: press Escape on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press Escape on “Maximum CPU percent”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="Esc forgets a changed limit: the final screen">
