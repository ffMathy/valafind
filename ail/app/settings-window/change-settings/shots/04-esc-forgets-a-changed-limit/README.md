# ChangeSettings · Esc forgets a changed limit

✅ **Holds.** In the redo, two ArrowRight steps took Maximum CPU from 30% to 40%. Pressing Esc closed the settings window, and when it opened again Maximum CPU reads "30%" (slider value 30). On the first try, two steps showed 70% instead of 40%; that try was redone and is not the basis of this verdict.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Esc forgets a changed limit
When the user moves Maximum CPU two steps up, to 40%, and presses Esc
Then the window closes
And when the settings open again, Maximum CPU reads 30%
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

4. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum CPU percent”">

5. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press ArrowRight on “Maximum CPU percent”">

6. after: press Escape on “Maximum CPU percent”<br>
   <img src="step-06.png" width="512" alt="step 6: after: press Escape on “Maximum CPU percent”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Index status and preferences”">

9. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press ArrowRight on “Maximum CPU percent”">

10. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press ArrowRight on “Maximum CPU percent”">

11. after: press Escape on “Maximum CPU percent”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Escape on “Maximum CPU percent”">

12. after: click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tray icon”">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="Esc forgets a changed limit: the final screen">
