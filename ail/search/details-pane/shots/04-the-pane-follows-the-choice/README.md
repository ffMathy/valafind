# DetailsPane · the pane follows the choice

✅ **Holds.** After choosing garden_roses.txt, the second of two results, the pane changed from garden_tomatoes.txt to that file. It shows "garden_roses.txt", "~/Documents", "TXT · 129 B · Modified Today 13:07" and "Match" 0.71. Its Preview starts with the file's first words, "Pruning roses in the garden: cut back old canes…", so it is at the top. The footer read "Up to date" before the search.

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

- typed “Documents/garden_tomatoes.txt” into “Path in the home folder, such as Docume…”
- typed “Growing tomatoes in the garden: plant s…” into “Contents”
- typed “Documents/garden_roses.txt” into “Path in the home folder, such as Docume…”
- typed “Pruning roses in the garden: cut back o…” into “Contents”
- typed “garden plants” into “Search files by meaning”
- ~/Documents/garden_tomatoes.txt, a text file about growing tomatoes in the garden, saved while the search box was empty
- ~/Documents/garden_roses.txt, a text file about pruning roses in the garden, saved while the search box was empty
- a search for "garden plants" returning both files

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden_tomatoes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden_tomatoes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Growing tomatoes in the garden: plant s…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Growing tomatoes in the garden: plant s…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/garden_roses.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/garden_roses.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Pruning roses in the garden: cut back o…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pruning roses in the garden: cut back o…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. after: click “garden_roses.txt”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “garden_roses.txt”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
