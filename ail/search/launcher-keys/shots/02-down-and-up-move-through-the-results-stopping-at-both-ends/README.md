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

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden-tomatoes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden-tomatoes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Tomatoes in the garden need staking, de…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Tomatoes in the garden need staking, de…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/garden-roses.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/garden-roses.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Roses in the garden need pruning in ear…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Roses in the garden need pruning in ear…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1 s">

9. after: type “Documents/garden-compost.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/garden-compost.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Compost for the garden needs green and …” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Compost for the garden needs green and …” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1.5 s">

13. after: type “garden” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “garden” into “Search files by meaning”">

14. after: wait 3 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 3 s">

15. after: wait 5 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 5 s">

16. after: wait 8 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 8 s">

17. after: wait 10 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 10 s">

18. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Restart Valafind” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 3 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 3 s">

21. after: click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tray icon”">

22. after: wait 2 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 2 s">

23. after: wait 3 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 3 s">

24. after: wait 0.7 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 0.7 s">

25. after: wait 0.7 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 0.7 s">

**The screen it ended on**, after: press ArrowDown on “Search files by meaning”

<img src="final.png" width="512" alt="Down and Up move through the results, stopping at both ends: the final screen">
