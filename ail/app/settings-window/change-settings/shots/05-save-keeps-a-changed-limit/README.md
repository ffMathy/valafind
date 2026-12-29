# ChangeSettings · Save keeps a changed limit

✅ **Holds.** Maximum disk busy read 25%; two ArrowRight steps moved it to 35%, and clicking "Save" closed the window. With the settings opened again, Maximum disk busy reads "35%" and its slider is at 35.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Save keeps a changed limit
When the user moves Maximum disk busy two steps up, to 35%, and clicks "Save"
Then when the settings open again, Maximum disk busy reads 35%
```

**Test data**

- Maximum disk busy changed from 25% to 35% and saved in Valafind's settings

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: press ArrowRight on “Maximum disk busy percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum disk busy percent”">

5. after: press ArrowRight on “Maximum disk busy percent”<br>
   <img src="step-05.png" width="512" alt="step 5: after: press ArrowRight on “Maximum disk busy percent”">

6. after: click “Save”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Save”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Main menu”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Main menu”">

9. after: click “Preferences”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Preferences”">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="Save keeps a changed limit: the final screen">
