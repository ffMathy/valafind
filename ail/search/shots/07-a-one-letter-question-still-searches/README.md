# SearchFiles · a one-letter question still searches

✅ **Holds.** After typing "a" (footer read "Up to date" beforehand), the launcher lists three results, travel.txt 0.68, recipe.txt 0.66 and garden.txt 0.66, each with a score bar, under "Best matches by meaning" with "3 results · 1302 ms". No word in the excerpts or under "Why it matched" has a light-blue highlight behind semibold text.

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
- typed “The tomato plants need water every morn…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Bake the bread at two hundred degrees f…” into “Contents”
- typed “Documents/travel.txt” into “Path in the home folder, such as Docume…”
- typed “The flight to Lisbon leaves on Friday m…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "The tomato plants need water every morning during the summer."
- ~/Documents/recipe.txt: "Bake the bread at two hundred degrees for forty minutes, then let it cool on a rack."
- ~/Documents/travel.txt: "The flight to Lisbon leaves on Friday morning and we return the following Sunday."

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tomato plants need water every morn…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tomato plants need water every morn…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Bake the bread at two hundred degrees f…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Bake the bread at two hundred degrees f…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”">

9. after: type “The flight to Lisbon leaves on Friday m…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “The flight to Lisbon leaves on Friday m…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 2 s">

12. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.1 s after type “a” into “Search files by meaning”">

14. 👁 watched, 3.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3.1 s after type “a” into “Search files by meaning”">

**The screen it ended on**, after: type “a” into “Search files by meaning”

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
