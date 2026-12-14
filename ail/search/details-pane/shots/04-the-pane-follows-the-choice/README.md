# DetailsPane · the pane follows the choice

✅ **Holds.** After choosing the second result, garden_watering_plan.txt is highlighted in the list. The pane switched to that file: it shows "garden_watering_plan.txt", "~/Documents", "TXT · 174 B · Modified Today 08:41" and Match 0.72. Its preview opens at the top, starting with the file's first words "Garden watering plan. Water the tomatoes…". The footer reads "Up to date".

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

- typed “Documents/garden_watering_plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden watering plan. Water the tomatoe…” into “Contents”
- typed “Documents/bicycle_repair_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Bicycle repair notes. To fix a slipped …” into “Contents”
- typed “repair and garden notes” into “Search files by meaning”
- ~/Documents/garden_watering_plan.txt, a short note about watering tomatoes and cucumbers
- ~/Documents/bicycle_repair_notes.txt, a short note about fixing a slipped bicycle chain
- both saved before searching "repair and garden notes", which gave 2 results

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden_watering_plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden_watering_plan.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Garden watering plan. Water the tomatoe…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Garden watering plan. Water the tomatoe…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/bicycle_repair_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/bicycle_repair_notes.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Bicycle repair notes. To fix a slipped …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Bicycle repair notes. To fix a slipped …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: type “repair and garden notes” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “repair and garden notes” into “Search files by meaning”">

**The screen it ended on**, after: click “garden_watering_plan.txt”

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
