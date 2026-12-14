# ActOnResult · Copy Path copies the full path and the launcher stays open

✅ **Holds.** With lease-deposit.txt chosen, clicking "Copy Path" put the full path on the clipboard. Reading the clipboard returned "/home/user/valafind/.ail/desktop/0/state/home/Documents/lease-deposit.txt", which is the file's full path in this desktop's home folder. The Valafind window stayed open with the result and details pane still showing.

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
- typed “The tenant pays a security deposit of t…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- typed “security deposit for the lease” into “Search files by meaning”
- chose “Read the clipboard” in “Tool to run”
- a text file ~/Documents/lease-deposit.txt about a tenant's security deposit for a lease

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “The tenant pays a security deposit of t…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “The tenant pays a security deposit of t…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “lease deposit” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 10 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 10 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: type “security deposit for the lease” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “security deposit for the lease” into “Search files by meaning”">

14. after: click “lease-deposit.txt”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “lease-deposit.txt”">

15. after: click “Copy Path”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Copy Path”">

16. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Copy Path copies the full path and the launcher stays open: the final screen">
