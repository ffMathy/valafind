# LauncherKeys · the first result is chosen as the results come

✅ **Holds.** After searching "travel budget", the list shows 2 results. The first row, travel-budget.txt (0.82), is highlighted as chosen. The details pane on the right shows the same result: travel-budget.txt, ~/Documents, Match 0.82, its 'Why it matched' text and its preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first result is chosen as the results come
When the user searches
Then the first result is chosen and the details pane shows it
```

**Test data**

- typed “travel budget” into “Search files by meaning”
- typed “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for the Lisbon trip: flig…” into “Contents”
- typed “Documents/trip-costs.txt” into “Path in the home folder, such as Docume…”
- typed “Trip costs summary: train tickets 80 eu…” into “Contents”
- chose “Restart Valafind” in “Tool to run”
- ~/Documents/travel-budget.txt with "Travel budget for the Lisbon trip: flights 420 euros, hotel 610 euros, meals 250 euros."
- ~/Documents/trip-costs.txt with "Trip costs summary: train tickets 80 euros, museum passes 45 euros, total travel spending for the budget review."

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Travel budget for the Lisbon trip: flig…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Travel budget for the Lisbon trip: flig…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/trip-costs.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/trip-costs.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Trip costs summary: train tickets 80 eu…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Trip costs summary: train tickets 80 eu…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 3 s">

8. before: wait 5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 5 s">

9. before: wait 8 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 8 s">

10. before: wait 10 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 10 s">

11. before: wait 15 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 15 s">

12. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-12.png" width="320" alt="step 12: before: choose “Restart Valafind” in “Tool to run”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 8 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 8 s">

15. before: click “Tray icon”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Tray icon”">

16. before: wait 3 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 3 s">

17. before: type “travel budget” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “travel budget” into “Search files by meaning”">

18. before: wait 3 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the first result is chosen as the results come: the final screen">
