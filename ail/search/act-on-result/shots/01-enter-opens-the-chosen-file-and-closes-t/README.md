# ActOnResult · Enter opens the chosen file and closes the launcher

✅ **Holds.** After searching "deposit" and moving to the second result (lease-agreement.txt) with ArrowDown, pressing Enter closed the launcher: only the desktop and its panel remain. The desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/1/state/home/Documents/lease-agreement.txt", so the second result's file was handed to the system's default opener.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter opens the chosen file and closes the launcher
Given the user searched and the second result is chosen
When the user presses Enter
Then the second result's file is opened with the system's default app, and the launcher closes
```

**Test data**

- typed “lease deposit” into “Search files by meaning”
- typed “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Elm Str…” into “Contents”
- typed “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”
- typed “Receipt for the security deposit paid t…” into “Contents”
- typed “deposit” into “Search files by meaning”
- ~/Documents/lease-agreement.txt, a lease agreement for a flat on Elm Street
- ~/Documents/deposit-receipt.txt, a receipt for the security deposit on the Elm Street flat

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lease deposit” into “Search files by meaning”">

3. after: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Lease agreement for the flat on Elm Str…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Receipt for the security deposit paid t…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Receipt for the security deposit paid t…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

10. after: wait 10 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 10 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “deposit” into “Search files by meaning”">

15. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowDown on “Search files by meaning”">

16. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after press Enter on “Search files by meaning”">

17. 👁 watched, 2.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.1 s after press Enter on “Search files by meaning”">

18. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter opens the chosen file and closes the launcher: the final screen">
