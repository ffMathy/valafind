# ActOnResult · Ctrl+Enter shows the file in the file manager

✅ **Holds.** After pressing Ctrl+Enter with the rental-deposit result chosen, the launcher window closed (the desktop now shows only the xfce4-panel). The desktop tools report "Opened by the app: /home/user/valafind/.ail/desktop/2/state/home/Documents", which is the chosen file's folder. No file manager answered, so the folder was opened.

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

- typed “deposit” into “Search files by meaning”
- typed “Documents/rental-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant paid a rental deposit of 120…” into “Contents”
- typed “rental deposit” into “Search files by meaning”
- a text file ~/Documents/rental-deposit.txt reading "The tenant paid a rental deposit of 1200 euros, refundable when the lease ends.", found by searching "deposit"

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/rental-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/rental-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “The tenant paid a rental deposit of 120…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “The tenant paid a rental deposit of 120…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “rental deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “rental deposit” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 10 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 10 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

11. after: type “rental deposit” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “rental deposit” into “Search files by meaning”">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “deposit” into “Search files by meaning”">

14. after: click “The tenant paid a rental deposit of 120…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “The tenant paid a rental deposit of 120…”">

15. 👁 watched, 1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after press Control+Enter on “Search files by meaning”">

16. 👁 watched, 2 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after press Control+Enter on “Search files by meaning”">

17. 👁 watched, 3 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after press Control+Enter on “Search files by meaning”">

18. 👁 watched, 4 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 4 s after press Control+Enter on “Search files by meaning”">

19. 👁 watched, 5.1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 5.1 s after press Control+Enter on “Search files by meaning”">

20. 👁 watched, 6 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 6 s after press Control+Enter on “Search files by meaning”">

**The screen it ended on**, after: press Control+Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Ctrl+Enter shows the file in the file manager: the final screen">
