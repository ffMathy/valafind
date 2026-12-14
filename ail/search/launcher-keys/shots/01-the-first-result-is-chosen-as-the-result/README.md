# LauncherKeys · the first result is chosen as the results come

✅ **Holds.** As soon as the results came (watched screen 4, still so now), the first row "travel-budget.txt" is highlighted as chosen. The details pane shows the same file: "travel-budget.txt", "~/Documents", "TXT · 105 B · Modified Today 12:02", Match 0.83, Why it matched and its Preview, with Open / Show in Files / Copy Path. No key was pressed after searching.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first result is chosen as the results come
When the user searches
Then the first result is chosen and the details pane shows it
```

**Test data**

- typed “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for the summer trip: flig…” into “Contents”
- typed “travel budget” into “Search files by meaning”
- a text file ~/Documents/travel-budget.txt reading "Travel budget for the summer trip: flights 420 euros, hotel 610 euros, food and train tickets 300 euros."

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Travel budget for the summer trip: flig…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Travel budget for the summer trip: flig…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after type “travel budget” into “Search files by meaning”">

6. 👁 watched, 2 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after type “travel budget” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after type “travel budget” into “Search files by meaning”">

8. 👁 watched, 4.1 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after type “travel budget” into “Search files by meaning”">

**The screen it ended on**, after: type “travel budget” into “Search files by meaning”

<img src="final.png" width="512" alt="the first result is chosen as the results come: the final screen">
