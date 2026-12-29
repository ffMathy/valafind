# IndexPanel · pausing shows in the panel

✅ **Holds.** After choosing "Pause indexing" in the launcher's menu, the Index panel's state reads "Paused by you" and the caption of "Phase 2 · Home folder" reads "0 of 0 · paused", ending in "· paused".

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

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: press ArrowDown<br>
   <img src="step-03.png" width="512" alt="step 3: after: press ArrowDown">

**The screen it ended on**, after: click “Pause indexing”

<img src="final.png" width="512" alt="pausing shows in the panel: the final screen">
