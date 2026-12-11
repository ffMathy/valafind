# CommandLine · --show opens the launcher

✅ **Holds.** After I closed the launcher, the desktop was empty. I ran 'valafind --show' and the status said 'exit code 0'. About 1.6 s later the Valafind launcher window opened, showing the search box 'Search files by meaning' and 'Search your files by meaning'.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: --show opens the launcher
Given Valafind runs and its launcher is closed
When the user runs Valafind with --show
Then the launcher opens
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--show” into “Options, such as --toggle”

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: wait 1 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1 s">

4. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Run Valafind from a terminal” in “Tool to run”">

5. after: type “--show” into “Options, such as --toggle”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “--show” into “Options, such as --toggle”">

6. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after click “Run tool”">

7. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after click “Run tool”">

8. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after click “Run tool”">

9. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after click “Run tool”">

10. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.6 s after click “Run tool”">

11. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--show opens the launcher: the final screen">
