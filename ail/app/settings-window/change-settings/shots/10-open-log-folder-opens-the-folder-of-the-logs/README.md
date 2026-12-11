# ChangeSettings · Open log folder opens the folder of the logs

✅ **Holds.** After clicking "Open log folder", the desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/0/state/data/logs". That is the "logs" folder in Valafind's data folder, matching the "Logs:" path shown in the General card.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open log folder opens the folder of the logs
When the user clicks "Open log folder"
Then the file manager opens the "logs" folder in Valafind's data folder
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: click “Tray icon”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Tray icon”">

3. before: click “Page down”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Page down”">

4. before: click “Page down”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Page down”">

5. before: click “Valafind Settings”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Valafind Settings”">

6. before: click “Line down”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Line down”">

7. before: click “Open log folder”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Open log folder”">

8. 👁 watched, 1 s after click “Open log folder”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1 s after click “Open log folder”">

9. 👁 watched, 2 s after click “Open log folder”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2 s after click “Open log folder”">

10. 👁 watched, 3 s after click “Open log folder”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 3 s after click “Open log folder”">

**The screen it ended on**

<img src="final.png" width="480" alt="Open log folder opens the folder of the logs: the final screen">
