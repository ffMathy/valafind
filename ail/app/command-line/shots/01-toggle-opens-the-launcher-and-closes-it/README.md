# CommandLine · --toggle opens the launcher and closes it again

✅ **Holds.** After the first `valafind --toggle` (Run tool) the launcher opened and the run ended right away with exit code 0, which I checked on the screens watched after that run. After the second `--toggle` the desktop shows no launcher window: only the panel and tray icon remain, and the status says "Run 2, Run Valafind from a terminal: done (valafind --toggle: exit code 0)". So the launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: --toggle opens the launcher and closes it again
Given Valafind runs and its launcher is closed
When the user runs Valafind with --toggle
Then the launcher opens, and the command ends at once with exit code 0
When the user runs Valafind with --toggle again
Then the launcher closes
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--toggle” into “Options, such as --toggle”

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: type “--toggle” into “Options, such as --toggle”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “--toggle” into “Options, such as --toggle”">

5. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after click “Run tool”">

6. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after click “Run tool”">

7. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after click “Run tool”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Run tool”">

10. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Run tool”">

11. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--toggle opens the launcher and closes it again: the final screen">
