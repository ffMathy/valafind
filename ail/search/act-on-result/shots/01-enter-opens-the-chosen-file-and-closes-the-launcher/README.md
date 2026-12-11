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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “lease deposit” into “Search files by meaning”">

2. before: wait 2 s<br>
   <img src="step-02.png" width="320" alt="step 2: before: wait 2 s">

3. before: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/lease-agreement.txt” into “Path in the home folder, such as Docume…”">

4. before: type “Residential lease agreement. The tenant…” into “Contents”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Residential lease agreement. The tenant…” into “Contents”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”">

7. before: type “Receipt for the lease deposit. Received…” into “Contents”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Receipt for the lease deposit. Received…” into “Contents”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: wait 4 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 4 s">

10. before: wait 5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 5 s">

11. before: wait 8 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 8 s">

12. before: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “lease deposit” into “Search files by meaning”">

13. before: wait 10 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 10 s">

14. before: wait 15 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 15 s">

15. before: wait 30 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 30 s">

16. before: click “Index status and preferences”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Index status and preferences”">

17. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-17.png" width="320" alt="step 17: before: choose “Restart Valafind” in “Tool to run”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: wait 4 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 4 s">

20. before: click “Tray icon”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Tray icon”">

21. before: wait 2 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 2 s">

22. before: wait 3 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 3 s">

23. before: press ArrowDown on “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: press ArrowDown on “Search files by meaning”">

24. before: press Enter on “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: before: press Enter on “Search files by meaning”">

25. 👁 watched, 0.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 0.5 s after press Enter on “Search files by meaning”">

26. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 1 s after press Enter on “Search files by meaning”">

27. 👁 watched, 1.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 1.5 s after press Enter on “Search files by meaning”">

28. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 2 s after press Enter on “Search files by meaning”">

29. 👁 watched, 2.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 2.5 s after press Enter on “Search files by meaning”">

30. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 3 s after press Enter on “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="Enter opens the chosen file and closes the launcher: the final screen">
