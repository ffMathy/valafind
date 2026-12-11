# SearchFiles · a one-letter question still searches

✅ **Holds.** After typing "a" the launcher lists 3 results under "Best matches by meaning" ("3 results · 922 ms"), each with a score: recipe.txt 0.67, garden.txt 0.67, notes.txt 0.66. None of the excerpts or the "Why it matched" text has a light-blue highlight behind semibold words. The footer reads "Up to date".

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
- typed “The tomatoes in the garden need water e…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Bake the bread at two hundred degrees f…” into “Contents”
- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Call the plumber on Monday about the le…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/garden.txt: "The tomatoes in the garden need water every morning in summer."
- ~/Documents/recipe.txt: "Bake the bread at two hundred degrees for forty minutes, then let it cool."
- ~/Documents/notes.txt: "Call the plumber on Monday about the leaking kitchen sink."

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tomatoes in the garden need water e…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tomatoes in the garden need water e…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Bake the bread at two hundred degrees f…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Bake the bread at two hundred degrees f…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Call the plumber on Monday about the le…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Call the plumber on Monday about the le…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 2 s">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a one-letter question still searches: the final screen">
