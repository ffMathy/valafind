# CommandLine · starting Valafind again shows the launcher of the copy that runs

✅ **Holds.** With the launcher closed (step 1), running Valafind from a terminal with no options brought up the running copy's launcher window ("Search your files by meaning", the filter chips, "Up to date"). The tool status reads "Run 1, Run Valafind from a terminal: done (valafind : exit code 0)": the new start ended with exit code 0.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: starting Valafind again shows the launcher of the copy that runs
Given Valafind runs and its launcher is closed
When the user starts Valafind again, with no options
Then the launcher of the running copy opens, and the new start ends with exit code 0
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after click “Run tool”">

5. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after click “Run tool”">

6. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="starting Valafind again shows the launcher of the copy that runs: the final screen">
