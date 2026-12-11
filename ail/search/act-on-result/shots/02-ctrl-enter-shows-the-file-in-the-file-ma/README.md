# ActOnResult · Ctrl+Enter shows the file in the file manager

✅ **Holds.** After Ctrl+Enter on the chosen result lease-deposit.txt, the launcher closed (only the xfce4-panel remains) and the desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/1/state/home/Documents", the file's folder, since no file manager answered.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Enter shows the file in the file manager
Given a result is chosen
When the user presses Ctrl+Enter
Then the file manager is asked to show the file; with no file manager answering, the file's folder is opened
And the launcher closes
```

**Test data**

- chose “Save a text file” in “Tool to run”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Elm Str…” into “Contents”
- typed “deposit” into “Search files by meaning”
- typed “deposit rent lease” into “Search files by meaning”
- typed “ctrl+enter” into “Keys to hold, such as ctrl+v”
- a text file Documents/lease-deposit.txt about a lease deposit, found by searching "deposit rent lease"

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a text file” in “Tool to run”">

3. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Lease agreement for the flat on Elm Str…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “deposit” into “Search files by meaning”">

7. after: wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 3 s">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: type “deposit rent lease” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “deposit rent lease” into “Search files by meaning”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. after: click “lease-deposit.txt”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “lease-deposit.txt”">

12. after: type “ctrl+enter” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+enter” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after click “Tap”">

14. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Tap”">

15. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after click “Tap”">

16. 👁 watched, 4.1 s after click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 4.1 s after click “Tap”">

17. 👁 watched, 5.1 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 5.1 s after click “Tap”">

18. 👁 watched, 6.1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 6.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Enter shows the file in the file manager: the final screen">
