# ActOnResult · Ctrl+Enter shows the file in the file manager

✅ **Holds.** With lease-deposit.txt chosen, Ctrl+Enter closed the launcher: it was gone about 3 s later. The desktop tools then reported "Opened by the app: /home/user/valafind/.ail/desktop/2/state/home/Documents", which is the file's folder (~/Documents). No file manager window appeared, so the folder fallback is what ran. I can't tell from the screen whether the app asked a file manager first.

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
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The rental lease says the security depo…” into “Contents”
- typed “security deposit” into “Search files by meaning”
- typed “security deposit returned to tenant” into “Search files by meaning”
- typed “lease deposit” into “Search files by meaning”
- a text file ~/Documents/lease-deposit.txt saying the security deposit of 1200 euros is returned when the tenant moves out, found by searching "lease deposit"

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “The rental lease says the security depo…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “The rental lease says the security depo…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “security deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “security deposit” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 8 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “deposit” into “Search files by meaning”">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: type “security deposit returned to tenant” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “security deposit returned to tenant” into “Search files by meaning”">

13. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “lease deposit” into “Search files by meaning”">

14. after: click “lease-deposit.txt”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “lease-deposit.txt”">

15. 👁 watched, 1.1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.1 s after press Control+Enter on “Search files by meaning”">

16. 👁 watched, 2.1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.1 s after press Control+Enter on “Search files by meaning”">

17. 👁 watched, 3.1 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3.1 s after press Control+Enter on “Search files by meaning”">

18. 👁 watched, 4 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 4 s after press Control+Enter on “Search files by meaning”">

19. 👁 watched, 5 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 5 s after press Control+Enter on “Search files by meaning”">

20. 👁 watched, 6 s after press Control+Enter on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 6 s after press Control+Enter on “Search files by meaning”">

**The screen it ended on**, after: press Control+Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Ctrl+Enter shows the file in the file manager: the final screen">
