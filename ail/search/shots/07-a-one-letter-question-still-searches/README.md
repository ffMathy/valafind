# SearchFiles · a one-letter question still searches

✅ **Holds.** After typing "a", the list shows "Best matches by meaning" and "3 results · 362 ms". travel.txt (0.68), garden.txt (0.68) and recipe.txt (0.67) are each listed with their score. After waiting for the second pass, no word in the excerpts, "Why it matched" or the preview has a light-blue highlight behind semibold text; all of it is plain text. The footer reads "Up to date".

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
- typed “The tomatoes in the garden need waterin…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Mix flour, sugar and eggs, then bake th…” into “Contents”
- typed “Documents/travel.txt” into “Path in the home folder, such as Docume…”
- typed “We booked a train ticket to Rome and a …” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "The tomatoes in the garden need watering every morning during a hot summer."
- ~/Documents/recipe.txt: "Mix flour, sugar and eggs, then bake the cake for forty minutes at 180 degrees."
- ~/Documents/travel.txt: "We booked a train ticket to Rome and a hotel near the station for the spring holiday."

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tomatoes in the garden need waterin…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tomatoes in the garden need waterin…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Mix flour, sugar and eggs, then bake th…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Mix flour, sugar and eggs, then bake th…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/travel.txt” into “Path in the home folder, such as Docume…”">

9. after: type “We booked a train ticket to Rome and a …” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “We booked a train ticket to Rome and a …” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

12. 👁 watched, 2.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after type “a” into “Search files by meaning”">

13. 👁 watched, 3.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after type “a” into “Search files by meaning”">

14. after: type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “a” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
