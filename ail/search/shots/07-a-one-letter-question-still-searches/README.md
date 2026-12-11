# SearchFiles · a one-letter question still searches

✅ **Holds.** With the three text files saved and the footer reading "Up to date", typing "a" searched. The launcher lists lease.txt (0.64), recipe.txt (0.64) and notes.txt (0.63) under "Best matches by meaning", with "3 results · 517 ms". No word in the excerpts or under "Why it matched" has a light blue highlight behind semibold text; the text is plain.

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

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The lease for the apartment says the te…” into “Contents”
- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we agreed to move the te…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Tomato soup recipe: roast the tomatoes …” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/lease.txt: "The lease for the apartment says the tenant pays a deposit of three months' rent."
- ~/Documents/notes.txt: "Meeting notes: we agreed to move the team offsite to March and book the train tickets early."
- ~/Documents/recipe.txt: "Tomato soup recipe: roast the tomatoes with garlic, then blend with basil and a little cream."

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease for the apartment says the te…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease for the apartment says the te…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Meeting notes: we agreed to move the te…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Meeting notes: we agreed to move the te…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Tomato soup recipe: roast the tomatoes …” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Tomato soup recipe: roast the tomatoes …” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

14. 👁 watched, 2.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2.1 s after type “a” into “Search files by meaning”">

15. 👁 watched, 3.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3.1 s after type “a” into “Search files by meaning”">

**The screen it ended on**, after: type “a” into “Search files by meaning”

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
