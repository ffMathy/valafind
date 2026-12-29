# SearchFiles · a one-letter question still searches

✅ **Holds.** With the footer reading "Up to date" before typing, entering "a" lists 3 results with their scores: garden.txt 0.70, recipe.txt 0.68 and budget.txt 0.61. No word is highlighted in the excerpts, under "Why it matched" or in the preview: all of that text is regular weight with no light blue behind words. The pale blue across the whole garden.txt row is the selected row.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a one-letter question still searches
Given a few text files, saved and indexed (the footer reads "Up to date") before anything is typed
When the user types "a"
Then the launcher lists results with their scores, and no word is highlighted (a highlight is light blue behind
semibold text; the coloured edges of smoothed text are not one)
```

**Test data**

- typed “Documents/garden.txt” into “Path in the home folder, such as Docume…”
- typed “A garden needs water and a sunny spot. …” into “Contents”
- typed “Documents/budget.txt” into “Path in the home folder, such as Docume…”
- typed “We agreed to cut the travel budget by t…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Bake a loaf of bread with flour, yeast …” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "A garden needs water and a sunny spot. Plant the tomatoes in May."
- ~/Documents/budget.txt: "We agreed to cut the travel budget by twenty percent next quarter. Marketing keeps a small reserve."
- ~/Documents/recipe.txt: "Bake a loaf of bread with flour, yeast and a pinch of salt. Let the dough rest for an hour before it goes in the oven."

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A garden needs water and a sunny spot. …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A garden needs water and a sunny spot. …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/budget.txt” into “Path in the home folder, such as Docume…”">

6. after: type “We agreed to cut the travel budget by t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “We agreed to cut the travel budget by t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Bake a loaf of bread with flour, yeast …” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Bake a loaf of bread with flour, yeast …” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 3 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 3 s">

12. 👁 watched, 1 s after type “a” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after type “a” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after type “a” into “Search files by meaning”">

14. 👁 watched, 3.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3.1 s after type “a” into “Search files by meaning”">

**The screen it ended on**, after: type “a” into “Search files by meaning”

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
