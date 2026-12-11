# ActOnResult · Enter opens the chosen file and closes the launcher

✅ **Holds.** With deposit-receipt.txt chosen as the second result for "lease deposit", pressing Enter closed the launcher: only the desktop is left on screen. The desktop tools report "Opened by the app: /home/user/valafind/.ail/desktop/0/state/home/Documents/deposit-receipt.txt", which is the second result's file, handed to the system to open.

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
- typed “Residential lease agreement. The tenant…” into “Contents”
- typed “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”
- typed “Receipt for the lease deposit. Received…” into “Contents”
- chose “Restart Valafind” in “Tool to run”
- Documents/lease-agreement.txt: a residential lease agreement mentioning the tenant's deposit
- Documents/deposit-receipt.txt: a receipt for the lease deposit
- Valafind restarted from Desktop tools so the Documents folder got indexed

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lease deposit” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Residential lease agreement. The tenant…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Residential lease agreement. The tenant…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”">

8. after: type “Receipt for the lease deposit. Received…” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Receipt for the lease deposit. Received…” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 4 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 4 s">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

12. after: wait 8 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 8 s">

13. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “lease deposit” into “Search files by meaning”">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 30 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 30 s">

17. after: click “Index status and preferences”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Index status and preferences”">

18. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Restart Valafind” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 4 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 4 s">

21. after: click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tray icon”">

22. after: wait 2 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 2 s">

23. after: wait 3 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 3 s">

24. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press ArrowDown on “Search files by meaning”">

25. 👁 watched, 0.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.5 s after press Enter on “Search files by meaning”">

26. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after press Enter on “Search files by meaning”">

27. 👁 watched, 1.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after press Enter on “Search files by meaning”">

28. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2 s after press Enter on “Search files by meaning”">

29. 👁 watched, 2.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.5 s after press Enter on “Search files by meaning”">

30. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter opens the chosen file and closes the launcher: the final screen">
