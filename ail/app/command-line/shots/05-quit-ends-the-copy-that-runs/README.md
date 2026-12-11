# CommandLine · --quit ends the copy that runs

✅ **Holds.** After "valafind --quit" the status reads "Run Valafind from a terminal: done (valafind --quit: exit code 0)". In the screens watched within a few seconds of the run, the Valafind tray icon left the xfce4-panel; the panel region now holds no tray icon. So the running copy ended and the command ended with exit code 0.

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

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: type “--quit” into “Options, such as --toggle”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “--quit” into “Options, such as --toggle”">

5. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Run tool”">

6. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after click “Run tool”">

7. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after click “Run tool”">

8. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after click “Run tool”">

9. 👁 watched, scroll to “Window: xfce4-panel”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, scroll to “Window: xfce4-panel”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--quit ends the copy that runs: the final screen">
