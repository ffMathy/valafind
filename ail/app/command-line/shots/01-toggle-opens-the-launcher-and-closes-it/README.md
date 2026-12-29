# CommandLine · --toggle opens the launcher and closes it again

✅ **Holds.** With Valafind running in the tray and its launcher closed, the first run of 'valafind --toggle' opened the launcher (search field, 'Best matches by meaning') and the command ended with exit code 0 (Run 1). The second run of --toggle closed it: the launcher window is gone from the desktop, only the panel with the tray icon remains, and the status says 'Run 2, Run Valafind from a terminal: done (valafind --toggle: exit code 0)'.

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

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: type “--toggle” into “Options, such as --toggle”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “--toggle” into “Options, such as --toggle”">

5. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Run tool”">

11. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Run tool”">

12. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after click “Run tool”">

13. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Run tool”">

14. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Run tool”">

15. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after click “Run tool”">

16. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--toggle opens the launcher and closes it again: the final screen">
