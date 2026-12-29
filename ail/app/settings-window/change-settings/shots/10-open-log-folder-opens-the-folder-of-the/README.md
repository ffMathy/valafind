# ChangeSettings · Open log folder opens the folder of the logs

✅ **Holds.** After one click on "Open log folder", the desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/1/state/data/logs". That is the "logs" folder in Valafind's data folder (.../state/data), and it matches the "Logs:" path shown in the settings. No file manager window is drawn on this test desktop; the desktop's own line records the folder handed to the system to open.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open log folder opens the folder of the logs
When the user clicks "Open log folder"
Then the file manager opens the "logs" folder in Valafind's data folder
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: click “Page down”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Page down”">

5. 👁 watched, 1 s after click “Open log folder”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Open log folder”">

6. 👁 watched, 2 s after click “Open log folder”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Open log folder”">

7. 👁 watched, 3 s after click “Open log folder”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Open log folder”">

8. 👁 watched, 4 s after click “Open log folder”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Open log folder”">

9. 👁 watched, 5 s after click “Open log folder”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5 s after click “Open log folder”">

**The screen it ended on**, after: click “Open log folder”

<img src="final.png" width="512" alt="Open log folder opens the folder of the logs: the final screen">
