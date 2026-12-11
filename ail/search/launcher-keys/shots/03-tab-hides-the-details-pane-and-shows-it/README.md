# LauncherKeys · Tab hides the details pane and shows it again

✅ **Holds.** Before the first Tab the details pane showed travel-budget.txt beside a narrow row whose excerpt ended "food and…". After Tab the pane was gone, the row filled the window's width and its excerpt ran to "…food and transport 300 euros." After Tab again the pane is back showing travel-budget.txt (Match 0.81, Why it matched, Preview, Open / Show in Files / Copy Path) and the row is narrow again.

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

- typed “travel budget” into “Search files by meaning”
- typed “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for the summer trip to Li…” into “Contents”
- chose “Install the model while Valafind runs” in “Tool to run”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- a text file ~/Documents/travel-budget.txt reading "Travel budget for the summer trip to Lisbon: flights 420 euros, hotel 610 euros, food and transport 300 euros."

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “travel budget” into “Search files by meaning”">

3. after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Travel budget for the summer trip to Li…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Travel budget for the summer trip to Li…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 10 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 10 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “travel budget” into “Search files by meaning”">

11. after: wait 20 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 20 s">

12. after: choose “Install the model while Valafind runs” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Install the model while Valafind runs” in “Tool to run”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

16. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “as normal” into “How it starts: as normal, without the m…”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: wait 5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 5 s">

19. after: click “Tray icon”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Tray icon”">

20. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “travel budget” into “Search files by meaning”">

21. after: wait 5 s<br>
   <img src="step-21.png" width="512" alt="step 21: after: wait 5 s">

22. after: press Tab on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Tab on “Search files by meaning”">

23. after: press Tab on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press Tab on “Search files by meaning”">

24. after: press Tab on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: after: press Tab on “Search files by meaning”">

**The screen it ended on**, after: press Tab on “Search files by meaning”

<img src="final.png" width="512" alt="Tab hides the details pane and shows it again: the final screen">
