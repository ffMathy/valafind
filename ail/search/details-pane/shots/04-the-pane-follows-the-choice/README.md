# DetailsPane · the pane follows the choice

✅ **Holds.** After choosing the second result, boat_repair.txt, the pane shows "boat_repair.txt", "~/Documents", "TXT · 153 B · Modified Today 12:04" and Match 0.72. Its Preview panel starts at the file's beginning, "Boat repair notes: sand the hull…", so it is scrolled to the top. Both files were saved while the search box was empty, and the footer reads "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the pane follows the choice
Given two or more results, their files indexed before the search (saved while the search box was empty, then the
footer read "Up to date")
When the user chooses another result
Then the pane shows that file, its preview scrolled to the top
```

**Test data**

- typed “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden plan for spring: tomatoes along …” into “Contents”
- typed “Documents/boat_repair.txt” into “Path in the home folder, such as Docume…”
- typed “Boat repair notes: sand the hull, patch…” into “Contents”
- typed “plans for the garden and boat” into “Search files by meaning”
- ~/Documents/garden_plan.txt: a garden plan text, saved with the search box empty
- ~/Documents/boat_repair.txt: boat repair notes text, saved with the search box empty
- search "plans for the garden and boat", which gives these 2 results

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Garden plan for spring: tomatoes along …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Garden plan for spring: tomatoes along …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/boat_repair.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/boat_repair.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Boat repair notes: sand the hull, patch…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Boat repair notes: sand the hull, patch…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “plans for the garden and boat” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “plans for the garden and boat” into “Search files by meaning”">

**The screen it ended on**, after: click “boat_repair.txt”

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
