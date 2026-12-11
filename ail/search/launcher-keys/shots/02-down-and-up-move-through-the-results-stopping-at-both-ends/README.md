# LauncherKeys · Down and Up move through the results, stopping at both ends

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Down and Up move through the results, stopping at both ends
Given three results
When the user presses Down three times
Then the third result is chosen, and the details pane shows it
When the user presses Up three times
Then the first result is chosen again
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/garden-tomatoes.txt” into “Path in the home folder, such as Docume…”
- typed “Tomatoes in the garden need staking, de…” into “Contents”
- typed “Documents/garden-roses.txt” into “Path in the home folder, such as Docume…”
- typed “Roses in the garden need pruning in ear…” into “Contents”
- typed “Documents/garden-compost.txt” into “Path in the home folder, such as Docume…”
- typed “Compost for the garden needs green and …” into “Contents”
- typed “garden” into “Search files by meaning”
- chose “Restart Valafind” in “Tool to run”

**Steps** (25)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/garden-tomatoes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/garden-tomatoes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Tomatoes in the garden need staking, de…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Tomatoes in the garden need staking, de…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/garden-roses.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/garden-roses.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Roses in the garden need pruning in ear…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Roses in the garden need pruning in ear…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1 s">

8. before: type “Documents/garden-compost.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Documents/garden-compost.txt” into “Path in the home folder, such as Docume…”">

9. before: type “Compost for the garden needs green and …” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Compost for the garden needs green and …” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 1.5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1.5 s">

12. before: type “garden” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “garden” into “Search files by meaning”">

13. before: wait 3 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 3 s">

14. before: wait 5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 5 s">

15. before: wait 8 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 8 s">

16. before: wait 10 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 10 s">

17. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-17.png" width="320" alt="step 17: before: choose “Restart Valafind” in “Tool to run”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: wait 3 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 3 s">

20. before: click “Tray icon”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Tray icon”">

21. before: wait 2 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 2 s">

22. before: wait 3 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 3 s">

23. before: wait 0.7 s<br>
   <img src="step-23.png" width="320" alt="step 23: before: wait 0.7 s">

24. before: wait 0.7 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 0.7 s">

25. before: press ArrowDown on “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: before: press ArrowDown on “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="Down and Up move through the results, stopping at both ends: the final screen">
