# CommandLine · --background leaves quietly when Valafind already runs

✅ **Holds.** Valafind was running (its tray icon is in the panel) and I had closed its launcher. Running it with --background opened nothing in the 3 s I watched: only the panel with the tray icon stayed on the desktop. The status says "Run Valafind from a terminal: done (valafind --background: exit code 0)".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: --background leaves quietly when Valafind already runs
Given Valafind runs and its launcher is closed
When the user runs Valafind with --background
Then nothing opens, and the command ends with exit code 0
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--background” into “Options, such as --toggle”

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: type “--background” into “Options, such as --toggle”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “--background” into “Options, such as --toggle”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--background leaves quietly when Valafind already runs: the final screen">
