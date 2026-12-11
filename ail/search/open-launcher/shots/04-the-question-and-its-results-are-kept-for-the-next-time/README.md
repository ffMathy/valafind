# OpenLauncher · the question and its results are kept for the next time

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the question and its results are kept for the next time
Given the user searched for something and closed the launcher with Esc
When the user presses Ctrl+Alt+Space
Then the launcher shows the same question, selected, and the same results with the same one chosen
And typing replaces the question
```

**Test data**

- typed “tractor parts for the workshop” into “Search files by meaning”
- typed “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”
- typed “Line 1 lists tractor parts for the work…” into “Contents”
- typed “Documents/tractor-repairs.txt” into “Path in the home folder, such as Docume…”
- chose “Restart Valafind” in “Tool to run”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (26)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “tractor parts for the workshop” into “Search files by meaning”">

2. before: wait 2 s<br>
   <img src="step-02.png" width="320" alt="step 2: before: wait 2 s">

3. before: type “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”">

4. before: type “Line 1 lists tractor parts for the work…” into “Contents”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Line 1 lists tractor parts for the work…” into “Contents”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “Documents/tractor-repairs.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Documents/tractor-repairs.txt” into “Path in the home folder, such as Docume…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 4 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 4 s">

9. before: wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 5 s">

10. before: wait 8 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 8 s">

11. before: wait 10 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 10 s">

12. before: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “tractor parts for the workshop” into “Search files by meaning”">

13. before: wait 15 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 15 s">

14. before: wait 20 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 20 s">

15. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-15.png" width="320" alt="step 15: before: choose “Restart Valafind” in “Tool to run”">

16. before: click “Run tool”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Run tool”">

17. before: wait 5 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 5 s">

18. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

19. before: click “Tap”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Tap”">

20. before: wait 3 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 3 s">

21. before: wait 3 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 3 s">

22. before: press ArrowDown on “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: before: press ArrowDown on “Search files by meaning”">

23. before: press Escape on “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: press Escape on “Search files by meaning”">

24. before: wait 1.5 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 1.5 s">

25. before: wait 2 s<br>
   <img src="step-25.png" width="320" alt="step 25: before: wait 2 s">

26. before: wait 1.5 s<br>
   <img src="step-26.png" width="320" alt="step 26: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the question and its results are kept for the next time: the final screen">
