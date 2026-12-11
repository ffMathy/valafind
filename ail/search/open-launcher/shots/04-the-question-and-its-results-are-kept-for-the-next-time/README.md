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

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “tractor parts for the workshop” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/tractor-parts.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Line 1 lists tractor parts for the work…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Line 1 lists tractor parts for the work…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/tractor-repairs.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/tractor-repairs.txt” into “Path in the home folder, such as Docume…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 4 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 4 s">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: wait 8 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 8 s">

12. after: wait 10 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 10 s">

13. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “tractor parts for the workshop” into “Search files by meaning”">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: wait 20 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 20 s">

16. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Restart Valafind” in “Tool to run”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: wait 5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 5 s">

19. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

21. after: wait 3 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 3 s">

22. after: wait 3 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 3 s">

23. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press ArrowDown on “Search files by meaning”">

24. after: press Escape on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press Escape on “Search files by meaning”">

25. after: wait 1.5 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 1.5 s">

26. after: wait 2 s<br>
   <img src="step-26.png" width="512" alt="step 26: after: wait 2 s">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
