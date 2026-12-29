# ActOnResult · Enter opens the chosen file and closes the launcher

✅ **Holds.** With the second result (rental-notes.txt) chosen, pressing Enter opened it: the desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/2/state/home/Documents/rental-notes.txt". The launcher closed: its window is gone from the screen and only the xfce4-panel window remains.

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
- typed “This is the lease for the apartment on …” into “Contents”
- typed “Documents/rental-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about renting a flat: the landlor…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/lease-deposit.txt, a text about the Mill Street lease and its negotiated deposit (first result)
- ~/Documents/rental-notes.txt, a text about renting a flat, the deposit and the rent (second result, the one opened)
- the search "the lease where we negotiated the deposit", with the second result chosen by ArrowDown

**Steps** (22)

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

6. after: type “This is the lease for the apartment on …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “This is the lease for the apartment on …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/rental-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/rental-notes.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Notes about renting a flat: the landlor…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Notes about renting a flat: the landlor…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press ArrowDown on “Search files by meaning”">

13. 👁 watched, 0.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after press Enter on “Search files by meaning”">

14. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after press Enter on “Search files by meaning”">

15. 👁 watched, 1.6 s after press Enter on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after press Enter on “Search files by meaning”">

16. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after press Enter on “Search files by meaning”">

17. 👁 watched, 2.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.5 s after press Enter on “Search files by meaning”">

18. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after press Enter on “Search files by meaning”">

19. 👁 watched, 3.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.5 s after press Enter on “Search files by meaning”">

20. 👁 watched, 4 s after press Enter on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 4 s after press Enter on “Search files by meaning”">

21. 👁 watched, 4.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 4.5 s after press Enter on “Search files by meaning”">

22. 👁 watched, 5 s after press Enter on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 5 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter opens the chosen file and closes the launcher: the final screen">
