# CommandLine · --quit ends the copy that runs

✅ **Holds.** After running `valafind --quit` with Valafind running in the background, the status reads "Run 1, Run Valafind from a terminal: done (valafind --quit: exit code 0)", so the command ended with exit code 0. Over the 4 seconds watched, no Valafind window or launcher was present; the desktop's tree holds only the xfce4-panel. That is the only sign the running copy ended within a few seconds: no tray icon is visible to confirm it directly.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: --quit ends the copy that runs
Given Valafind runs in the background
When the user runs Valafind with --quit
Then that copy ends within a few seconds, and the command ends with exit code 0
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--quit” into “Options, such as --toggle”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: type “--quit” into “Options, such as --toggle”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “--quit” into “Options, such as --toggle”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after click “Run tool”">

8. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--quit ends the copy that runs: the final screen">
