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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Travel budget for the summer trip: flig…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Travel budget for the summer trip: flig…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “travel budget” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “travel budget” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

6. before: wait 1.5 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1.5 s">

7. before: press Tab on “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: press Tab on “Search files by meaning”">

8. 👁 watched, 0.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 0.5 s after press Tab on “Search files by meaning”">

9. 👁 watched, 1.1 s after press Tab on “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1.1 s after press Tab on “Search files by meaning”">

10. 👁 watched, 1.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.5 s after press Tab on “Search files by meaning”">

11. 👁 watched, choose “Save a long text file” in “Tool to run”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, choose “Save a long text file” in “Tool to run”">

12. before: type “Documents/travel-plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Documents/travel-plan.txt” into “Path in the home folder, such as Docume…”">

13. before: type “2000” into “Characters of filler before the ending,…”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “2000” into “Characters of filler before the ending,…”">

14. before: type “Travel budget for the summer trip: flig…” into “The ending, a sentence”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “Travel budget for the summer trip: flig…” into “The ending, a sentence”">

15. before: click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Run tool”">

16. before: wait 2 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 2 s">

17. before: type “travel budget summer trip” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “travel budget summer trip” into “Search files by meaning”">

18. before: wait 2.5 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 2.5 s">

19. before: wait 4 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 4 s">

20. before: wait 5 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 5 s">

21. before: wait 8 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 8 s">

22. before: press Tab on “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: before: press Tab on “Search files by meaning”">

23. 👁 watched, 0.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 0.5 s after press Tab on “Search files by meaning”">

24. 👁 watched, 1 s after press Tab on “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 1 s after press Tab on “Search files by meaning”">

25. 👁 watched, press Tab on “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, press Tab on “Search files by meaning”">

26. 👁 watched, 0.5 s after press Tab on “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 0.5 s after press Tab on “Search files by meaning”">

27. 👁 watched, 1 s after press Tab on “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 1 s after press Tab on “Search files by meaning”">

28. 👁 watched, wait 10 s<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, wait 10 s">

29. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-29.png" width="320" alt="step 29: before: choose “Restart Valafind” in “Tool to run”">

30. before: click “Run tool”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Run tool”">

31. before: wait 4 s<br>
   <img src="step-31.png" width="320" alt="step 31: before: wait 4 s">

32. before: click “Tray icon”<br>
   <img src="step-32.png" width="320" alt="step 32: before: click “Tray icon”">

33. before: wait 3 s<br>
   <img src="step-33.png" width="320" alt="step 33: before: wait 3 s">

34. before: type “travel budget summer trip” into “Search files by meaning”<br>
   <img src="step-34.png" width="320" alt="step 34: before: type “travel budget summer trip” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="Tab hides the details pane and shows it again: the final screen">
