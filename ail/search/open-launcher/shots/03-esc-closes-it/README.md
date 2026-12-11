# OpenLauncher · Esc closes it

✅ **Holds.** The launcher was open: Esc was pressed in its "Search files by meaning" box. After waiting 1.5 s the screen shows only the desktop with the xfce4-panel and its tray icon. No Valafind window is on screen or in the accessibility tree, so the launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Esc closes it
Given the launcher is open
When the user presses Esc
Then the launcher closes
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (1)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="Esc closes it: the final screen">
