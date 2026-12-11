# ActOnResult · Copy Path copies the full path and the launcher stays open

✅ **Holds.** I clicked "Copy Path" with lease-deposit.txt (~/Documents) chosen. Reading the clipboard then gave the full path "/home/user/valafind/.ail/desktop/2/state/home/Documents/lease-deposit.txt", which is the file's absolute path under this desktop's home folder. The Valafind launcher is still open and still shows the result and the details pane.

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
- typed “The lease deposit of 1200 euros is retu…” into “Contents”
- typed “lease deposit returned” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- chose “Read the clipboard” in “Tool to run”
- a text file ~/Documents/lease-deposit.txt containing "The lease deposit of 1200 euros is returned when the tenant moves out and the flat is in good order."
- a search for "lease deposit returned" that found it as the one result

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “The lease deposit of 1200 euros is retu…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “The lease deposit of 1200 euros is retu…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “lease deposit returned” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “lease deposit returned” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 10 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 10 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 20 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 20 s">

11. after: wait 30 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 30 s">

12. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 2 s">

16. after: wait 3 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 3 s">

17. after: click “Copy Path”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Copy Path”">

18. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Read the clipboard” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="Copy Path copies the full path and the launcher stays open: the final screen">
