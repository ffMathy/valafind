# ActOnResult · Enter opens the chosen file and closes the launcher

✅ **Holds.** With the second result (apartment-rent.txt) chosen, pressing Enter once closed the launcher: its window is gone from the screen and the tree, leaving only the panel with the tray icon. The desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/1/state/home/Documents/apartment-rent.txt", which is the second result's file.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter opens the chosen file and closes the launcher
Given the user searched and the second result is chosen
When the user presses Enter
Then the second result's file is opened with the system's default app, and the launcher closes
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The lease was signed after we negotiate…” into “Contents”
- typed “Documents/apartment-rent.txt” into “Path in the home folder, such as Docume…”
- typed “The apartment rent is due on the first …” into “Contents”
- typed “Documents/landlord-letter.txt” into “Path in the home folder, such as Docume…”
- typed “Dear landlord, please return our securi…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- Documents/lease-deposit.txt: a sentence about signing the lease and negotiating the deposit (first result, 0.86)
- Documents/apartment-rent.txt: a sentence about the rent due each month and the landlord keeping the deposit (second result, 0.75)
- Documents/landlord-letter.txt: a letter asking the landlord to return the security deposit (third result, 0.73)
- the search "lease deposit", with the second result chosen by ArrowDown

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

6. after: type “The lease was signed after we negotiate…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “The lease was signed after we negotiate…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/apartment-rent.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/apartment-rent.txt” into “Path in the home folder, such as Docume…”">

9. after: type “The apartment rent is due on the first …” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “The apartment rent is due on the first …” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Documents/landlord-letter.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Documents/landlord-letter.txt” into “Path in the home folder, such as Docume…”">

12. after: type “Dear landlord, please return our securi…” into “Contents”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Dear landlord, please return our securi…” into “Contents”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “lease deposit” into “Search files by meaning”">

15. after: wait 4 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 4 s">

16. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press ArrowDown on “Search files by meaning”">

17. 👁 watched, 0.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after press Enter on “Search files by meaning”">

18. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after press Enter on “Search files by meaning”">

19. 👁 watched, 1.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after press Enter on “Search files by meaning”">

20. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after press Enter on “Search files by meaning”">

21. 👁 watched, 2.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after press Enter on “Search files by meaning”">

22. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after press Enter on “Search files by meaning”">

23. 👁 watched, 3.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.5 s after press Enter on “Search files by meaning”">

24. 👁 watched, 4 s after press Enter on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 4 s after press Enter on “Search files by meaning”">

25. 👁 watched, 4.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 4.5 s after press Enter on “Search files by meaning”">

26. 👁 watched, 5 s after press Enter on “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 5 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter opens the chosen file and closes the launcher: the final screen">
