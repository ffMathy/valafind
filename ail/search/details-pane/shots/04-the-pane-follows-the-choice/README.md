# DetailsPane · the pane follows the choice

✅ **Holds.** Before the choice the pane showed tomato_garden.txt, the first result. After I clicked tomato_soup.txt, the pane shows "tomato_soup.txt", "~/Documents", "TXT · 155 B · Modified Today 11:53" and Match 0.77. Its Preview panel begins with the file's first words, "Recipe for tomato soup: roast ripe tomatoes…", so it is scrolled to the top.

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

- typed “Documents/tomato_garden.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on growing tomatoes in the garden…” into “Contents”
- typed “Documents/tomato_soup.txt” into “Path in the home folder, such as Docume…”
- typed “Recipe for tomato soup: roast ripe toma…” into “Contents”
- typed “tomatoes” into “Search files by meaning”
- ~/Documents/tomato_garden.txt with notes on growing tomatoes, saved while the search box was empty
- ~/Documents/tomato_soup.txt with a tomato soup recipe, saved next; the footer read "Up to date" before searching "tomatoes"

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/tomato_garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/tomato_garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on growing tomatoes in the garden…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on growing tomatoes in the garden…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/tomato_soup.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/tomato_soup.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Recipe for tomato soup: roast ripe toma…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Recipe for tomato soup: roast ripe toma…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: wait 2 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 2 s">

10. after: click “tomato_soup.txt”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “tomato_soup.txt”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
