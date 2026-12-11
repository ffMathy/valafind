# ActOnResult · Copy Path copies the full path and the launcher stays open

✅ **Holds.** After clicking "Copy Path" with lease-deposit.txt chosen, the launcher window is still open and still shows the result and its details pane. Reading the clipboard returns the file's full absolute path "/home/user/valafind/.ail/desktop/2/state/home/Documents/lease-deposit.txt", not just its name or ~/Documents.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Copy Path copies the full path and the launcher stays open
Given a result is chosen
When the user clicks "Copy Path"
Then the clipboard holds the file's full path, and the launcher stays open
```

**Test data**

- typed “deposit” into “Search files by meaning”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant paid a security deposit of 1…” into “Contents”
- typed “security deposit for the flat lease” into “Search files by meaning”
- chose “Read the clipboard” in “Tool to run”
- a text file ~/Documents/lease-deposit.txt reading "The tenant paid a security deposit of 1200 euros for the lease of the flat."

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The tenant paid a security deposit of 1…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The tenant paid a security deposit of 1…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “deposit” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “deposit” into “Search files by meaning”">

5. before: wait 5 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 5 s">

6. before: wait 8 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 8 s">

7. before: wait 10 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 10 s">

8. before: type “deposit” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “deposit” into “Search files by meaning”">

9. 👁 watched, 3 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 3 s after type “deposit” into “Search files by meaning”">

10. 👁 watched, 6 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 6 s after type “deposit” into “Search files by meaning”">

11. 👁 watched, type “security deposit for the flat lease” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, type “security deposit for the flat lease” into “Search files by meaning”">

12. 👁 watched, 1 s after type “security deposit for the flat lease” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 1 s after type “security deposit for the flat lease” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “security deposit for the flat lease” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 2.1 s after type “security deposit for the flat lease” into “Search files by meaning”">

14. 👁 watched, 3 s after type “security deposit for the flat lease” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 3 s after type “security deposit for the flat lease” into “Search files by meaning”">

15. before: click “lease-deposit.txt”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “lease-deposit.txt”">

16. before: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-16.png" width="320" alt="step 16: before: choose “Read the clipboard” in “Tool to run”">

17. before: click “Run tool”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Run tool”">

18. before: wait 1.5 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Copy Path copies the full path and the launcher stays open: the final screen">
