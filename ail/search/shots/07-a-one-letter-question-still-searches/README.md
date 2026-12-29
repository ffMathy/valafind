# SearchFiles · a one-letter question still searches

✅ **Holds.** With "a" typed, the launcher lists 3 results with their scores (garden.txt 0.71, travel.txt 0.68, recipe.txt 0.66) under "Best matches by meaning", "3 results · 367 ms". No word in the excerpts, "Why it matched" or the preview has a light blue background or semibold text; the only light blue is the selected first row.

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
- typed “A garden needs water and sun. Plant the…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Mix flour, eggs and milk into a batter.…” into “Contents”
- typed “Documents/travel.txt” into “Path in the home folder, such as Docume…”
- typed “The train to the coast leaves at nine. …” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "A garden needs water and sun. Plant the tomatoes in May and pick them in August."
- ~/Documents/recipe.txt: "Mix flour, eggs and milk into a batter. Fry a thin pancake on each side until golden."
- ~/Documents/travel.txt: "The train to the coast leaves at nine. Pack a raincoat and a map for the walk along the cliffs."

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A garden needs water and sun. Plant the…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A garden needs water and sun. Plant the…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Mix flour, eggs and milk into a batter.…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Mix flour, eggs and milk into a batter.…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”">

9. after: type “The train to the coast leaves at nine. …” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “The train to the coast leaves at nine. …” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 3 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 3 s">

**The screen it ended on**, after: type “a” into “Search files by meaning”

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
