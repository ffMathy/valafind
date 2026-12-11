# SettingsWindow · the settings window shows every setting with its current value

✅ **Holds.** Settings opened from the launcher's settings button. Top of the window (seen in earlier steps): the shortcut reads Ctrl+Alt+Space with "Default: Ctrl+Alt+Space" under it; the home folder row has Remove; Maximum CPU reads 30, Maximum disk busy 25, Maximum GPU 30; "Pause indexing on battery power" is pressed. Now: Dimensions reads 768; the model row reads "Detected: /home/user/valafind/.ail/desktop/0/state/data/models/embeddinggemma-2"; Language reads "System default"; "Start Valafind when I log in" is off; "Install new versions automatically" is pressed (on); Version 1.0.0 and "Logs: /home/user/valafind/.ail/desktop/0/state/data/logs" with "Open log folder" are the last rows.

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

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

**The screen it ended on**, after: click “Line down”

<img src="final.png" width="512" alt="the settings window shows every setting with its current value: the final screen">
