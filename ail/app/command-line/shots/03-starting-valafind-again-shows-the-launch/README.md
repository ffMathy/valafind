# CommandLine · starting Valafind again shows the launcher of the copy that runs

✅ **Holds.** Before the run, the launcher was closed (only a black desktop showed). After running Valafind from a terminal with no options, the launcher window reopened, showing "Search your files by meaning" and the search box. The tool status reads "Run Valafind from a terminal: done (valafind : exit code 0)".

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

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="starting Valafind again shows the launcher of the copy that runs: the final screen">
