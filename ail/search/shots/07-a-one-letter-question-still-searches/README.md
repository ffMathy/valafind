# SearchFiles · a one-letter question still searches

✅ **Holds.** Before typing, the footer read "Up to date" and the hint "Search your files by meaning" was shown. After typing "a" once, "Searching…" appeared, then three results each with a score: lease.txt 0.65, recipe.txt 0.64 and notes.txt 0.64, under "Best matches by meaning" with "3 results · 373 ms". No word or sentence is highlighted in the result excerpts or under "Why it matched"; the selected first row is only shaded as the current selection.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a one-letter question still searches
Given a few text files, saved and indexed (the footer reads "Up to date") before anything is typed
When the user types "a"
Then the launcher lists results with their scores, and nothing is highlighted
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a deposit equal to thre…” into “Contents”
- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we agreed to cut the tra…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Pancake recipe: whisk two eggs with mil…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent. We negotiated the deposit down from four months."
- ~/Documents/notes.txt: "Meeting notes: we agreed to cut the travel budget next quarter and move the team offsite to spring."
- ~/Documents/recipe.txt: "Pancake recipe: whisk two eggs with milk and flour, then fry in butter until golden."

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The tenant pays a deposit equal to thre…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Meeting notes: we agreed to cut the tra…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Meeting notes: we agreed to cut the tra…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

9. before: type “Pancake recipe: whisk two eggs with mil…” into “Contents”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Pancake recipe: whisk two eggs with mil…” into “Contents”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 1.5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1.5 s">

12. before: type “a” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “a” into “Search files by meaning”">

13. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

14. 👁 watched, 2 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 2 s after type “a” into “Search files by meaning”">

15. 👁 watched, 3 s after type “a” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 3 s after type “a” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a one-letter question still searches: the final screen">
