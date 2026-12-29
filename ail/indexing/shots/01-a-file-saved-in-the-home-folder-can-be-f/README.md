# Indexing · a file saved in the home folder can be found by meaning, one in a skipped folder cannot

✅ **Holds.** With the footer reading "Up to date", searching "breakfast with syrup" shows "1 result · 473 ms": a single row, pancakes.txt in ~/Recipes. The copy in code/app/node_modules is not listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file saved in the home folder can be found by meaning, one in a skipped folder cannot
Given the user saved "Recipes/pancakes.txt" and "code/app/node_modules/pancakes.txt" in the home folder, both
reading "Pancakes: mix flour, eggs and milk, then fry them in butter and serve with maple syrup."
When indexing is done and the launcher's footer reads "Up to date"
And the user searches "breakfast with syrup"
Then there is "1 result", pancakes.txt in ~/Recipes
```

**Test data**

- typed “Recipes/pancakes.txt” into “Path in the home folder, such as Docume…”
- typed “Pancakes: mix flour, eggs and milk, the…” into “Contents”
- typed “code/app/node_modules/pancakes.txt” into “Path in the home folder, such as Docume…”
- typed “breakfast with syrup” into “Search files by meaning”
- ~/Recipes/pancakes.txt reading "Pancakes: mix flour, eggs and milk, then fry them in butter and serve with maple syrup."
- ~/code/app/node_modules/pancakes.txt with the same text

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Recipes/pancakes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Recipes/pancakes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Pancakes: mix flour, eggs and milk, the…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Pancakes: mix flour, eggs and milk, the…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “code/app/node_modules/pancakes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “code/app/node_modules/pancakes.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. 👁 watched, 1.1 s after type “breakfast with syrup” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after type “breakfast with syrup” into “Search files by meaning”">

9. 👁 watched, 2 s after type “breakfast with syrup” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after type “breakfast with syrup” into “Search files by meaning”">

10. 👁 watched, 3.1 s after type “breakfast with syrup” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after type “breakfast with syrup” into “Search files by meaning”">

**The screen it ended on**, after: type “breakfast with syrup” into “Search files by meaning”

<img src="final.png" width="512" alt="a file saved in the home folder can be found by meaning, one in a skipped folder cannot: the final screen">
