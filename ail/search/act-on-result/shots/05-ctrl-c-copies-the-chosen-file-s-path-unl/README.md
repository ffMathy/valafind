# ActOnResult · Ctrl+C copies the chosen file's path unless text is selected in the search box

❌ **Does not hold.** not decided after 30 actions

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
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant paid a security deposit of 1…” into “Contents”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- chose “Run Valafind from a terminal” in “Tool to run”
- typed “ctrl+c” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

5. after: type “The tenant paid a security deposit of 1…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The tenant paid a security deposit of 1…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “deposit” into “Search files by meaning”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 20 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 20 s">

12. after: wait 30 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 30 s">

13. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Run Valafind from a terminal” in “Tool to run”">

17. after: wait 5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 5 s">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

19. after: click “lease-deposit.txt”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “lease-deposit.txt”">

20. after: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

21. after: click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tap”">

22. after: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-22.png" width="512" alt="step 22: after: choose “Read the clipboard” in “Tool to run”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: wait 1.5 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 1.5 s">

25. after: click “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Search files by meaning”">

26. after: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="512" alt="step 26: after: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

27. after: click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: after: click “Tap”">

**The screen it ended on**, after: type “ctrl+c” into “Keys to hold, such as ctrl+v”

<img src="final.png" width="512" alt="Ctrl+C copies the chosen file's path unless text is selected in the search box: the final screen">
