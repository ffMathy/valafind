# CommandLine · --quit ends the copy that runs

✅ **Holds.** Valafind was running in the background, with its tray icon in the xfce4-panel (seen before the run). After the run the status says "Run 2, Run Valafind from a terminal: done (valafind --quit: exit code 0)". In the screens watched over the next 5 seconds, the 'Window: xfce4-panel' region no longer holds the tray icon, so that copy ended within a few seconds.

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
- chose “Install the model while Valafind runs” in “Tool to run”
- chose “Restart Valafind (also without the mode…” in “Tool to run”

**Steps** (23)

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

8. 👁 watched, choose “Install the model while Valafind runs” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, choose “Install the model while Valafind runs” in “Tool to run”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after click “Run tool”">

11. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after click “Run tool”">

12. 👁 watched, choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, choose “Restart Valafind (also without the mode…” in “Tool to run”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after click “Run tool”">

15. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after click “Run tool”">

16. 👁 watched, choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, choose “Run Valafind from a terminal” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “--quit” into “Options, such as --toggle”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “--quit” into “Options, such as --toggle”">

19. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Run tool”">

20. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after click “Run tool”">

21. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after click “Run tool”">

22. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 4 s after click “Run tool”">

23. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 5 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--quit ends the copy that runs: the final screen">
