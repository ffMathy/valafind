# ActOnResult · Enter opens the chosen file and closes the launcher

✅ **Holds.** With the second result (lease-renewal.txt) chosen, pressing Enter opened it through the system: the desktop tools report "Opened by the app: /home/user/valafind/.ail/desktop/2/state/home/Documents/lease-renewal.txt". The launcher window then closed, and only the xfce4-panel window is left on the desktop.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter opens the chosen file and closes the launcher
Given the user searched and the second result is chosen
When the user presses Enter
Then the second result's file is opened with the system's default app, and the launcher closes
```

**Test data**

- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Residential lease agreement. The tenant…” into “Contents”
- typed “Documents/lease-renewal.txt” into “Path in the home folder, such as Docume…”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/lease-deposit.txt: a residential lease about the deposit
- ~/Documents/lease-renewal.txt: a residential lease where the security deposit was negotiated down to one month's rent
- a search for "the lease where we negotiated the deposit…" that listed both files, with lease-renewal.txt second

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Residential lease agreement. The tenant…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Residential lease agreement. The tenant…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/lease-renewal.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease-renewal.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. after: wait 2 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 2 s">

10. after: click “lease-renewal.txt”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “lease-renewal.txt”">

11. 👁 watched, 1.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after press Enter on “Search files by meaning”">

12. 👁 watched, 2.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after press Enter on “Search files by meaning”">

13. 👁 watched, 3.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after press Enter on “Search files by meaning”">

14. 👁 watched, 4.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4.1 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter opens the chosen file and closes the launcher: the final screen">
