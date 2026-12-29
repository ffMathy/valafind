# ChangeSettings · Save keeps a changed limit

✅ **Holds.** Maximum disk busy started at 25%, was moved two steps up to 35% and saved, which closed the window. After opening the settings again, Maximum disk busy reads "35%" and its slider is at 35.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Save keeps a changed limit
When the user moves Maximum disk busy two steps up, to 35%, and clicks "Save"
Then when the settings open again, Maximum disk busy reads 35%
```

**Test data**

- Maximum disk busy changed from 25% to 35% and saved in Valafind's settings

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: press ArrowRight on “Maximum disk busy percent”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press ArrowRight on “Maximum disk busy percent”">

4. after: press ArrowRight on “Maximum disk busy percent”<br>
   <img src="step-04.png" width="512" alt="step 4: after: press ArrowRight on “Maximum disk busy percent”">

5. after: click “Save”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Save”">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="Save keeps a changed limit: the final screen">
