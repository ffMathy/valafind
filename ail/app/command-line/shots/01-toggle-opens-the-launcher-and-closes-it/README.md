# CommandLine · --toggle opens the launcher and closes it again

✅ **Holds.** With Valafind running in the tray and its launcher closed, the first "valafind --toggle" opened the launcher and the command ended at once with "exit code 0" (Run 1). The second "valafind --toggle" (Run 2, exit code 0) closed it: the launcher window is gone from the desktop and only the panel with the tray icon remains.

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
- Valafind running in the tray with its launcher closed by its Close button
- two terminal runs of valafind --toggle

**Steps** (21)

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

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

11. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.5 s after click “Run tool”">

12. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.5 s after click “Run tool”">

15. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after click “Run tool”">

16. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after click “Run tool”">

17. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Run tool”">

18. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.6 s after click “Run tool”">

19. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3 s after click “Run tool”">

20. 👁 watched, 3.5 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3.5 s after click “Run tool”">

21. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 4 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="--toggle opens the launcher and closes it again: the final screen">
