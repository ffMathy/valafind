# SearchFiles · a one-letter question still searches

✅ **Holds.** With "a" in the search box, the launcher lists 3 results under "Best matches by meaning" with their scores: garden.txt 0.69, trip.txt 0.68 and recipe.txt 0.66. No word is highlighted in the excerpts, "Why it matched" or the preview: all of that text is plain, with no light blue behind semibold words. The pale blue on the first row is the row selection.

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
- typed “The garden needs a new fence before spr…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Pancake recipe: whisk two eggs with a c…” into “Contents”
- typed “Documents/trip.txt” into “Path in the home folder, such as Docume…”
- typed “Trip plan: take the morning train to th…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "The garden needs a new fence before spring. Plant tomatoes along a sunny wall and water them every morning."
- ~/Documents/recipe.txt: "Pancake recipe: whisk two eggs with a cup of flour and a glass of milk. Fry in butter until golden."
- ~/Documents/trip.txt: "Trip plan: take the morning train to the coast, walk along the beach and visit the old lighthouse."

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The garden needs a new fence before spr…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The garden needs a new fence before spr…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Pancake recipe: whisk two eggs with a c…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pancake recipe: whisk two eggs with a c…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/trip.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/trip.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Trip plan: take the morning train to th…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Trip plan: take the morning train to th…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 2 s">

12. 👁 watched, 1 s after type “a” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after type “a” into “Search files by meaning”">

13. 👁 watched, 2 s after type “a” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after type “a” into “Search files by meaning”">

14. 👁 watched, 3 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3 s after type “a” into “Search files by meaning”">

15. after: type “a” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “a” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
