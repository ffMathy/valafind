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
- typed “Documents/rent-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The rent deposit of 1200 euros is paid …” into “Contents”
- chose “Restart Valafind” in “Tool to run”
- typed “ctrl+c” into “Keys to hold, such as ctrl+v”
- chose “Read the clipboard” in “Tool to run”
- typed “ctrl+a” into “Keys to hold, such as ctrl+v”

**Steps** (27)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: wait 2 s<br>
   <img src="step-01.png" width="320" alt="step 1: before: wait 2 s">

2. before: type “Documents/rent-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/rent-deposit.txt” into “Path in the home folder, such as Docume…”">

3. before: type “The rent deposit of 1200 euros is paid …” into “Contents”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “The rent deposit of 1200 euros is paid …” into “Contents”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

6. before: type “deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “deposit” into “Search files by meaning”">

7. before: wait 5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 5 s">

8. before: wait 10 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 10 s">

9. before: wait 15 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 15 s">

10. before: wait 20 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 20 s">

11. before: wait 30 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 30 s">

12. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-12.png" width="320" alt="step 12: before: choose “Restart Valafind” in “Tool to run”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 5 s">

15. before: click “Tray icon”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Tray icon”">

16. before: wait 2 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 2 s">

17. before: wait 3 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 3 s">

18. before: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

19. before: click “Tap”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Tap”">

20. before: choose “Read the clipboard” in “Tool to run”<br>
   <img src="step-20.png" width="320" alt="step 20: before: choose “Read the clipboard” in “Tool to run”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. before: wait 1.5 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 1.5 s">

23. before: click “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Search files by meaning”">

24. before: type “ctrl+a” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-24.png" width="320" alt="step 24: before: type “ctrl+a” into “Keys to hold, such as ctrl+v”">

25. before: click “Tap”<br>
   <img src="step-25.png" width="320" alt="step 25: before: click “Tap”">

26. before: type “ctrl+c” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-26.png" width="320" alt="step 26: before: type “ctrl+c” into “Keys to hold, such as ctrl+v”">

27. before: click “Tap”<br>
   <img src="step-27.png" width="320" alt="step 27: before: click “Tap”">

**The screen it ended on**

<img src="final.png" width="480" alt="Ctrl+C copies the chosen file's path unless text is selected in the search box: the final screen">
