# OpenLauncher · Esc closes it

✅ **Holds.** Before the step the launcher was open, with its "Search files by meaning" box focused. One Esc press there closed it: the desktop now shows only the xfce4-panel window and its tray icon, and no Valafind window is on screen.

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

**The screen it ended on**, after: press Escape on “Search files by meaning”

<img src="final.png" width="512" alt="Esc closes it: the final screen">
