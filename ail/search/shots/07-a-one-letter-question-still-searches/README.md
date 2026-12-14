# SearchFiles · a one-letter question still searches

✅ **Holds.** Before typing, the footer read "Up to date". After typing "a", the launcher lists 2 results under "Best matches by meaning" ("2 results · 486 ms"): garden.txt scores 0.67 and lease.txt scores 0.62, each with its score bar. No word in the excerpts, "Why it matched" or the preview has a light-blue highlight or semibold text; all of it is plain.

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
- typed “Tomatoes need full sun and steady water…” into “Contents”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a deposit equal to thre…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "Tomatoes need full sun and steady watering through the summer."
- ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Tomatoes need full sun and steady water…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Tomatoes need full sun and steady water…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

6. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

10. 👁 watched, 2.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.1 s after type “a” into “Search files by meaning”">

11. 👁 watched, 3.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.1 s after type “a” into “Search files by meaning”">

**The screen it ended on**, after: type “a” into “Search files by meaning”

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
