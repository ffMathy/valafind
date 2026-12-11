# SettingsWindow · the settings window shows every setting with its current value

✅ **Holds.** Settings opened from the tray's "Settings…". Top of the window (checked earlier): shortcut "Ctrl+Alt+Space" with "Default: Ctrl+Alt+Space" under it; "Your home folder" with its path and "Remove"; Maximum CPU 30%, Maximum disk busy 25%, Maximum GPU 30%; pause on battery switch pressed (on). Now visible: Dimensions reads 768 and the model row reads "Detected: /home/user/valafind/.ail/desktop/1/state/data/models/embeddinggemma-2"; Language reads "System default"; "Start Valafind when I log in" switch is off; "Install new versions automatically" switch is on; at the end, Version 1.0.0 and "Logs: /home/user/valafind/.ail/desktop/1/state/data/logs" with "Open log folder".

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

- nothing typed or made beyond what the steps below show

**Steps** (13)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: click “Tray icon”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Tray icon”">

3. before: click “Page down”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Page down”">

4. before: click “Page down”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Page down”">

5. before: click “Close”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Close”">

6. before: click “Tray icon”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Tray icon”">

7. before: click “Page down”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Page down”">

8. before: scroll to “Indexing only while the computer is idle”<br>
   <img src="step-08.png" width="320" alt="step 8: before: scroll to “Indexing only while the computer is idle”">

9. before: press End on “Reset”<br>
   <img src="step-09.png" width="320" alt="step 9: before: press End on “Reset”">

10. before: click “Right-click the next click”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Right-click the next click”">

11. before: click “Right-click the next click”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Right-click the next click”">

12. before: click “Page down”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Page down”">

13. before: press End on “Position”<br>
   <img src="step-13.png" width="320" alt="step 13: before: press End on “Position”">

**The screen it ended on**

<img src="final.png" width="480" alt="the settings window shows every setting with its current value: the final screen">
