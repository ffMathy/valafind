# ActOnResult · Ctrl+Enter shows the file in the file manager

✅ **Holds.** After Ctrl+Enter with the lease.txt result chosen, the desktop shows "Opened by the app: /home/user/valafind/.ail/desktop/2/state/home/Documents", the folder of the chosen file (no file manager window is present, so the folder was opened as the fallback), and the launcher window is gone: only the panel with the tray icon remains.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Enter shows the file in the file manager
Given a result is chosen
When the user presses Ctrl+Enter
Then the file manager is asked to show the file; with no file manager answering, the file's folder is opened
And the launcher closes
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “This is the lease where we negotiated t…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- a text file ~/Documents/lease.txt reading "This is the lease where we negotiated the deposit with the landlord down to one month of rent."
- a search for "lease deposit" with the lease.txt result chosen

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

6. after: type “This is the lease where we negotiated t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “This is the lease where we negotiated t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “lease deposit” into “Search files by meaning”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. 👁 watched, 1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after press Control+Enter on “Search files by meaning”">

12. 👁 watched, 2 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after press Control+Enter on “Search files by meaning”">

13. 👁 watched, 3 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after press Control+Enter on “Search files by meaning”">

14. 👁 watched, 4 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4 s after press Control+Enter on “Search files by meaning”">

15. 👁 watched, 5 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 5 s after press Control+Enter on “Search files by meaning”">

16. 👁 watched, 6 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 6 s after press Control+Enter on “Search files by meaning”">

17. 👁 watched, 7 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 7 s after press Control+Enter on “Search files by meaning”">

18. 👁 watched, 8.1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 8.1 s after press Control+Enter on “Search files by meaning”">

**The screen it ended on**, after: press Control+Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Ctrl+Enter shows the file in the file manager: the final screen">
