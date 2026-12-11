# DetailsPane · the pane follows the choice

✅ **Holds.** After choosing the second result, bike_repair.txt (its row is highlighted), the pane shows "bike_repair.txt", "~/Documents" and "TXT · 122 B · Modified Today 13:43". It also shows Match 0.66. Its Preview begins with the file's first words, "Bike repair notes: patch the rear tyre…", so it is scrolled to the top. Before the choice the pane showed garden_plan.txt.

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
- typed “Garden plan for spring: plant tomatoes,…” into “Contents”
- typed “Documents/bike_repair.txt” into “Path in the home folder, such as Docume…”
- typed “Bike repair notes: patch the rear tyre,…” into “Contents”
- typed “garden seedlings tomatoes” into “Search files by meaning”
- ~/Documents/garden_plan.txt with "Garden plan for spring: plant tomatoes, carrots and basil in the raised beds, water the seedlings every morning."
- ~/Documents/bike_repair.txt with "Bike repair notes: patch the rear tyre, oil the chain, then ride to the garden centre to buy seedlings and tomato plants."
- both saved while the search box was empty; the footer then read "Up to date"; the search "garden seedlings tomatoes" gave 2 results

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden_plan.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Garden plan for spring: plant tomatoes,…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Garden plan for spring: plant tomatoes,…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/bike_repair.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/bike_repair.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Bike repair notes: patch the rear tyre,…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Bike repair notes: patch the rear tyre,…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: type “garden seedlings tomatoes” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “garden seedlings tomatoes” into “Search files by meaning”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. after: click “bike_repair.txt”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “bike_repair.txt”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
