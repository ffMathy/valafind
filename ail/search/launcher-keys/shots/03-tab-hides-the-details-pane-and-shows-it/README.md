# LauncherKeys · Tab hides the details pane and shows it again

✅ **Holds.** With results shown and the details pane visible, Tab hid the pane. The travel-budget.txt row then filled the width, and its excerpt ran to the full sentence instead of being cut at "local tr…". Tab again brought the pane back, showing travel-budget.txt (~/Documents, TXT · 108 B, Match 0.83, Why it matched, Preview), the chosen result. The proof shows a clean cycle (steps 16 and 17) after earlier presses that only aligned the starting state.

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
- typed “Travel budget for the summer trip: flig…” into “Contents”
- a text file ~/Documents/travel-budget.txt reading "Travel budget for the summer trip: flights 420 euros, hotel 600 euros, meals and local transport 300 euros.", found by the question "travel budget"

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “travel budget” into “Search files by meaning”">

3. after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Travel budget for the summer trip: flig…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Travel budget for the summer trip: flig…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 8 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

12. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “travel budget” into “Search files by meaning”">

13. after: press Tab on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Tab on “Search files by meaning”">

14. after: press Tab on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Tab on “Search files by meaning”">

15. after: press Tab on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press Tab on “Search files by meaning”">

16. after: press Tab on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Tab on “Search files by meaning”">

17. after: press Tab on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Tab on “Search files by meaning”">

**The screen it ended on**, after: press Tab on “Search files by meaning”

<img src="final.png" width="512" alt="Tab hides the details pane and shows it again: the final screen">
