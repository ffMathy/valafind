# TrayMenu · clicking the tray icon opens the launcher

✅ **Holds.** After I closed the launcher, one click on the tray icon in the xfce4-panel brought the launcher back. It shows the search box "Describe what you are looking for", "Best matches by meaning", the type filters and "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: clicking the tray icon opens the launcher
Given Valafind runs and its icon is in the tray
When the user clicks the icon
Then the launcher opens
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

**The screen it ended on**, after: click “Tray icon”

<img src="final.png" width="512" alt="clicking the tray icon opens the launcher: the final screen">
