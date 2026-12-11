# OpenLauncher · Esc closes it

✅ **Holds.** The launcher was open, with its "Search files by meaning" box focused. After one Esc press the Valafind window is gone: the accessibility tree now lists only the xfce4-panel window and the desktop tools, and the screen shows no launcher.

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

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="Esc closes it: the final screen">
