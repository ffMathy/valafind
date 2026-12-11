# CommandLine · --quit ends the copy that runs

✅ **Holds.** Valafind ran in the background, with its launcher closed and no window open. Running "valafind --quit" from a terminal ended with status "Run Valafind from a terminal: done (valafind --quit: exit code 0)". On the screens watched over the next 6 s and on the screen now, no Valafind window remains; only the xfce4-panel window is on the desktop. The screenshot does not show the tray area, so the tray icon's disappearance itself could not be seen.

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

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: wait 1 s<br>
   <img src="step-02.png" width="512" alt="step 2: after: wait 1 s">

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

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5.1 s after click “Run tool”">

10. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6.1 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--quit ends the copy that runs: the final screen">
