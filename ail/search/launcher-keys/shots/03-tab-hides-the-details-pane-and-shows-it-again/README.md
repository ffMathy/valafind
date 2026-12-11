# LauncherKeys · Tab hides the details pane and shows it again

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Tab hides the details pane and shows it again
Given results are shown with the details pane
When the user presses Tab
Then the pane is gone and the rows fill the width, their excerpts longer
When the user presses Tab again
Then the pane is back, showing the chosen result
```

**Test data**

- typed “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for the summer trip: flig…” into “Contents”
- typed “travel budget” into “Search files by meaning”
- chose “Save a long text file” in “Tool to run”
- typed “Documents/travel-plan.txt” into “Path in the home folder, such as Docume…”
- typed “2000” into “Characters of filler before the ending,…”
- typed “Travel budget for the summer trip: flig…” into “The ending, a sentence”
- typed “travel budget summer trip” into “Search files by meaning”
- chose “Restart Valafind” in “Tool to run”

**Steps** (34)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Travel budget for the summer trip: flig…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Travel budget for the summer trip: flig…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “travel budget” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. 👁 watched, 0.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after press Tab on “Search files by meaning”">

9. 👁 watched, 1.1 s after press Tab on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after press Tab on “Search files by meaning”">

10. 👁 watched, 1.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after press Tab on “Search files by meaning”">

11. 👁 watched, choose “Save a long text file” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, choose “Save a long text file” in “Tool to run”">

12. after: press Tab on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Tab on “Search files by meaning”">

13. after: type “Documents/travel-plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Documents/travel-plan.txt” into “Path in the home folder, such as Docume…”">

14. after: type “2000” into “Characters of filler before the ending,…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “2000” into “Characters of filler before the ending,…”">

15. after: type “Travel budget for the summer trip: flig…” into “The ending, a sentence”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Travel budget for the summer trip: flig…” into “The ending, a sentence”">

16. after: click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Run tool”">

17. after: wait 2 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 2 s">

18. after: type “travel budget summer trip” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “travel budget summer trip” into “Search files by meaning”">

19. after: wait 2.5 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 2.5 s">

20. after: wait 4 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 4 s">

21. after: wait 5 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 5 s">

22. after: wait 8 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 8 s">

23. 👁 watched, 0.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after press Tab on “Search files by meaning”">

24. 👁 watched, 1 s after press Tab on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after press Tab on “Search files by meaning”">

25. 👁 watched, press Tab on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, press Tab on “Search files by meaning”">

26. 👁 watched, 0.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.5 s after press Tab on “Search files by meaning”">

27. 👁 watched, 1 s after press Tab on “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1 s after press Tab on “Search files by meaning”">

28. 👁 watched, wait 10 s<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, wait 10 s">

29. after: press Tab on “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: after: press Tab on “Search files by meaning”">

30. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-30.png" width="512" alt="step 30: after: choose “Restart Valafind” in “Tool to run”">

31. after: click “Run tool”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Run tool”">

32. after: wait 4 s<br>
   <img src="step-32.png" width="512" alt="step 32: after: wait 4 s">

33. after: click “Tray icon”<br>
   <img src="step-33.png" width="512" alt="step 33: after: click “Tray icon”">

34. after: wait 3 s<br>
   <img src="step-34.png" width="512" alt="step 34: after: wait 3 s">

**The screen it ended on**, after: type “travel budget summer trip” into “Search files by meaning”

<img src="final.png" width="512" alt="Tab hides the details pane and shows it again: the final screen">
