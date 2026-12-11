# CommandLine · --toggle opens the launcher and closes it again

❌ **Does not hold.** The first `valafind --toggle` opened the launcher and the status said "exit code 0". I then pressed Enter on the focused "Run tool" button to run `--toggle` a second time. The status again says "Run Valafind from a terminal: done (valafind --toggle: exit code 0)", but the Valafind launcher window is still open on every screen watched for 3 s afterwards: the search box, "Search your files by meaning" and the filter chips are all still showing. The spec says "When the user runs Valafind with --toggle again, Then the launcher closes". The status line reads the same after both runs, so it cannot show on its own that the second run happened.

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

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Run Valafind from a terminal” in “Tool to run”">

4. after: type “--toggle” into “Options, such as --toggle”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “--toggle” into “Options, such as --toggle”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after click “Run tool”">

9. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.5 s after click “Run tool”">

10. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after click “Run tool”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. 👁 watched, 0.6 s after press Enter on “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after press Enter on “Run tool”">

13. 👁 watched, 1.1 s after press Enter on “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after press Enter on “Run tool”">

14. 👁 watched, 1.5 s after press Enter on “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after press Enter on “Run tool”">

15. 👁 watched, 2 s after press Enter on “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after press Enter on “Run tool”">

16. 👁 watched, 2.6 s after press Enter on “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.6 s after press Enter on “Run tool”">

17. 👁 watched, 3 s after press Enter on “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after press Enter on “Run tool”">

**The screen it ended on**, after: press Enter on “Run tool”

<img src="final.png" width="512" alt="--toggle opens the launcher and closes it again: the final screen">
