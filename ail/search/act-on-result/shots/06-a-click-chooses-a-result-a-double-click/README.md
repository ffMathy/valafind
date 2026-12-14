# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** Clicking the third result, lease-office.txt, chose it and the details pane showed it. Double-clicking it closed the launcher, so only the desktop is left, and the desktop tools report "Opened by the app: /home/user/valafind/.ail/desktop/1/state/home/Documents/lease-office.txt".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a click chooses a result, a double click opens it
Given three results
When the user clicks the third
Then it is chosen and the details pane shows it
When the user double-clicks it
Then it is opened and the launcher closes
```

**Test data**

- typed “lease deposit” into “Search files by meaning”
- typed “Documents/lease-flat.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat: the tenan…” into “Contents”
- typed “Documents/lease-office.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the office: the com…” into “Contents”
- typed “Documents/lease-garage.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the garage: the ten…” into “Contents”
- chose “List the home folder” in “Tool to run”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- three text files in Documents about lease deposits: lease-flat.txt, lease-office.txt and lease-garage.txt, found by the search "lease deposit"

**Steps** (28)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lease deposit” into “Search files by meaning”">

3. after: type “Documents/lease-flat.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-flat.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Lease agreement for the flat: the tenan…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Lease agreement for the flat: the tenan…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/lease-office.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/lease-office.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Lease agreement for the office: the com…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Lease agreement for the office: the com…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Documents/lease-garage.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/lease-garage.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Lease agreement for the garage: the ten…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Lease agreement for the garage: the ten…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 5 s">

13. after: wait 10 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 10 s">

14. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “lease deposit” into “Search files by meaning”">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

17. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “List the home folder” in “Tool to run”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-19.png" width="512" alt="step 19: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

20. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “as normal” into “How it starts: as normal, without the m…”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: click “Tray icon”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tray icon”">

23. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “lease deposit” into “Search files by meaning”">

24. after: click “lease-office.txt”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “lease-office.txt”">

25. after: click “Double-click the next click”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Double-click the next click”">

26. 👁 watched, 1 s after click “lease-office.txt”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after click “lease-office.txt”">

27. 👁 watched, 2 s after click “lease-office.txt”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “lease-office.txt”">

28. 👁 watched, 3 s after click “lease-office.txt”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after click “lease-office.txt”">

**The screen it ended on**, after: click “lease-office.txt”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
