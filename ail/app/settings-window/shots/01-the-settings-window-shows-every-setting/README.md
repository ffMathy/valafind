# SettingsWindow · the settings window shows every setting with its current value

✅ **Holds.** After a fresh first-start restart, Settings opened from the launcher. Before scrolling it showed the shortcut "Ctrl+Alt+Space" with "Default: Ctrl+Alt+Space", the "Your home folder (path)" row with Remove, Maximum CPU 30, disk busy 25 and GPU 30, and "Pause indexing on battery power" pressed. Now it shows Dimensions "768" and "Detected: /home/user/valafind/.ail/desktop/0/state/data/models/embeddinggemma-2". Language reads "System default", "Start Valafind when I log in" is not pressed and "Install new versions automatically" is pressed. At the end it shows Version 1.0.0 and "Logs: /home/user/valafind/.ail/desktop/0/state/data/logs" with "Open log folder".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the settings window shows every setting with its current value
Given the settings were never changed, on Linux, with the model in place and Valafind started from a build folder
When the settings window opens
Then the shortcut reads "Ctrl+Alt+Space" with "Default: Ctrl+Alt+Space" under it
And the folders card lists "Your home folder" and the home folder's path, with "Remove"
And Maximum CPU reads 30%, Maximum disk busy 25% and Maximum GPU 30%, and pause on battery is on
And Dimensions reads 768, and the model row says "Detected:" and the model's folder
And Language reads "System default", start at login is off and automatic updates are on
And the version and the log folder are shown at the end
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as on its first start” into “How it starts: as normal, without the m…”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “as on its first start” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Index status and preferences”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: click “Index status and preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Index status and preferences”">

8. after: click “Main menu”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Main menu”">

**The screen it ended on**, after: click “Page down”

<img src="final.png" width="512" alt="the settings window shows every setting with its current value: the final screen">
