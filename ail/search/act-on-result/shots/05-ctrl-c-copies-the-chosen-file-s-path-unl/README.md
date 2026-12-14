# ActOnResult · Ctrl+C copies the chosen file's path unless text is selected in the search box

✅ **Holds.** With lease.txt chosen and "deposit" typed, Ctrl+C put lease.txt's full path in the clipboard: the earlier read gave the home folder path ending in /Documents/lease.txt. After Ctrl+A selected the question, Ctrl+C put "deposit" in the clipboard: the status reads "Run 4, Read the clipboard: done (deposit)".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+C copies the chosen file's path unless text is selected in the search box
Given the question "deposit" is typed and a result is chosen
When the user presses Ctrl+C
Then the clipboard holds the chosen file's full path
When the user selects the question with Ctrl+A and presses Ctrl+C
Then the clipboard holds "deposit"
```

**Test data**

- typed “deposit” into “Search files by meaning”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a security deposit of 1…” into “Contents”
- chose “Install the model while Valafind runs” in “Tool to run”
- chose “Read the clipboard” in “Tool to run”
- a text file ~/Documents/lease.txt saying the tenant pays a security deposit of 1200 euros, so that "deposit" finds it
- the model installed while Valafind ran, so the file was indexed

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

4. after: type “The tenant pays a security deposit of 1…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “The tenant pays a security deposit of 1…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 1.6 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.6 s after type “deposit” into “Search files by meaning”">

7. 👁 watched, 3 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after type “deposit” into “Search files by meaning”">

8. 👁 watched, 4.6 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.6 s after type “deposit” into “Search files by meaning”">

9. 👁 watched, 6.1 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6.1 s after type “deposit” into “Search files by meaning”">

10. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “deposit” into “Search files by meaning”">

11. after: wait 8 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 8 s">

12. after: wait 10 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 10 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: wait 15 s, not the 30 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s, not the 30 s asked for: a wait is at most 15 s, so a longer one takes several">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: choose “Install the model while Valafind runs” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Install the model while Valafind runs” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. 👁 watched, 1.1 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after type “deposit” into “Search files by meaning”">

19. 👁 watched, 2.1 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after type “deposit” into “Search files by meaning”">

20. 👁 watched, choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, choose “Read the clipboard” in “Tool to run”">

21. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “deposit” into “Search files by meaning”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: press Control+a on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press Control+a on “Search files by meaning”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Ctrl+C copies the chosen file's path unless text is selected in the search box: the final screen">
