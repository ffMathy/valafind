# SearchFiles · a one-letter question still searches

✅ **Holds.** With the footer reading "Up to date" before typing, typing "a" lists recipe.txt 0.66, garden.txt 0.66 and travel.txt 0.64 under "Best matches by meaning" ("3 results · 529 ms"). No word in the excerpts, the "Why it matched" text or the preview has a light-blue background with semibold text.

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
- typed “Tomatoes need full sun and water every …” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Bake the bread at two hundred degrees f…” into “Contents”
- typed “Documents/travel.txt” into “Path in the home folder, such as Docume…”
- typed “Our trip to Lisbon in May: we took the …” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "Tomatoes need full sun and water every morning. Basil grows well next to them."
- ~/Documents/recipe.txt: "Bake the bread at two hundred degrees for forty minutes, then let it cool on a rack."
- ~/Documents/travel.txt: "Our trip to Lisbon in May: we took the tram up the hill and ate grilled sardines by the river."

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Tomatoes need full sun and water every …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Tomatoes need full sun and water every …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Bake the bread at two hundred degrees f…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Bake the bread at two hundred degrees f…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Our trip to Lisbon in May: we took the …” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Our trip to Lisbon in May: we took the …” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 3 s">

14. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

15. 👁 watched, 2 s after type “a” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after type “a” into “Search files by meaning”">

16. 👁 watched, 3 s after type “a” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after type “a” into “Search files by meaning”">

**The screen it ended on**, after: type “a” into “Search files by meaning”

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
