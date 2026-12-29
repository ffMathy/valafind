# ActOnResult · Copy Path copies the full path and the launcher stays open

✅ **Holds.** With lease-deposit.txt chosen, one click on "Copy Path" left the clipboard holding "/home/user/valafind/.ail/desktop/0/state/home/Documents/lease-deposit.txt", the file's full path, and the Valafind launcher is still open showing the search "deposit" and the chosen result.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Copy Path copies the full path and the launcher stays open
Given a result is chosen
When the user clicks "Copy Path"
Then the clipboard holds the file's full path, and the launcher stays open
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “This is the lease where we negotiated t…” into “Contents”
- typed “deposit” into “Search files by meaning”
- chose “Read the clipboard” in “Tool to run”
- a text file Documents/lease-deposit.txt reading "This is the lease where we negotiated the deposit with the landlord. The deposit is two months of rent."
- a search for "deposit" with lease-deposit.txt as the only, chosen result

**Steps** (11)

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

6. after: type “This is the lease where we negotiated t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “This is the lease where we negotiated t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “deposit” into “Search files by meaning”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: click “Copy Path”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Copy Path”">

11. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Read the clipboard” in “Tool to run”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Copy Path copies the full path and the launcher stays open: the final screen">
