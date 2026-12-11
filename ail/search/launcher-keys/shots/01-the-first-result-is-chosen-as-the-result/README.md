# LauncherKeys · the first result is chosen as the results come

✅ **Holds.** After searching "travel budget", the first row (travel-budget.txt, 0.83) is highlighted as chosen. The details pane shows the same file: travel-budget.txt, ~/Documents, Match 0.83, why it matched, and its preview text.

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
- typed “Travel budget for the summer trip: flig…” into “Contents”
- typed “Documents/trip-costs.txt” into “Path in the home folder, such as Docume…”
- typed “Trip costs for the holiday: train ticke…” into “Contents”
- chose “List folders in Valafind's settings” in “Tool to run”
- ~/Documents/travel-budget.txt: "Travel budget for the summer trip: flights 420 euros, hotel 610 euros, meals and trains 300 euros."
- ~/Documents/trip-costs.txt: "Trip costs for the holiday: train tickets 180 euros, rental car 240 euros, museum passes 60 euros."

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “travel budget” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Travel budget for the summer trip: flig…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Travel budget for the summer trip: flig…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/trip-costs.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/trip-costs.txt” into “Path in the home folder, such as Docume…”">

8. after: type “Trip costs for the holiday: train ticke…” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Trip costs for the holiday: train ticke…” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: wait 8 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 8 s">

12. after: wait 10 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 10 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “” into “Search files by meaning”">

15. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “travel budget” into “Search files by meaning”">

**The screen it ended on**, after: choose “List folders in Valafind's settings” in “Tool to run”

<img src="final.png" width="512" alt="the first result is chosen as the results come: the final screen">
