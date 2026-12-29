# ChangeSettings · Open log folder opens the folder of the logs

✅ **Holds.** After one click on "Open log folder", the desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/0/state/data/logs", which is the "logs" folder in Valafind's data folder and matches the path the settings show ("Logs: /home/user/valafind/.ail/desktop/0/state/data/logs"). This desktop shows no file manager window of its own; it records the folder the app asked the system to open.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Open log folder opens the folder of the logs
When the user clicks "Open log folder"
Then the file manager opens the "logs" folder in Valafind's data folder
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Page down”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Page down”">

4. 👁 watched, 1 s after click “Open log folder”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Open log folder”">

5. 👁 watched, 2 s after click “Open log folder”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after click “Open log folder”">

6. 👁 watched, 3 s after click “Open log folder”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Open log folder”">

7. 👁 watched, 4 s after click “Open log folder”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4 s after click “Open log folder”">

8. 👁 watched, 5 s after click “Open log folder”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 5 s after click “Open log folder”">

**The screen it ended on**, after: click “Open log folder”

<img src="final.png" width="512" alt="Open log folder opens the folder of the logs: the final screen">
