# IndexPanel · pausing shows in the panel

✅ **Holds.** After choosing "Pause indexing" in the Main menu, the Index panel's state reads "Paused by you" (amber dot). The Phase 2 · Home folder tab's caption reads "0 of 0 · paused".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pausing shows in the panel
When the user chooses "Pause indexing" in the launcher's menu
Then the state reads "Paused by you" and Phase 2's caption ends "· paused"
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (3)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: wait 0.8 s<br>
   <img src="step-02.png" width="320" alt="step 2: before: wait 0.8 s">

3. before: click “Pause indexing”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Pause indexing”">

**The screen it ended on**

<img src="final.png" width="480" alt="pausing shows in the panel: the final screen">
