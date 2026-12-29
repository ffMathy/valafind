# IndexPanel · pausing shows in the panel

✅ **Holds.** After choosing "Pause indexing" in the launcher's main menu, the Index panel shows the state "Paused by you" with an amber dot, and the "Phase 2 · Home folder" tab's caption reads "0 of 0 · paused", ending in "· paused".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pausing shows in the panel
When the user chooses "Pause indexing" in the launcher's menu
Then the state reads "Paused by you" and Phase 2's caption ends "· paused"
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. 👁 watched, 0.5 s after click “Pause indexing”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Pause indexing”">

4. 👁 watched, 1 s after click “Pause indexing”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Pause indexing”">

5. 👁 watched, 1.5 s after click “Pause indexing”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Pause indexing”">

6. 👁 watched, 2 s after click “Pause indexing”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Pause indexing”">

7. 👁 watched, 2.5 s after click “Pause indexing”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.5 s after click “Pause indexing”">

8. 👁 watched, 3 s after click “Pause indexing”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after click “Pause indexing”">

**The screen it ended on**, after: click “Pause indexing”

<img src="final.png" width="512" alt="pausing shows in the panel: the final screen">
