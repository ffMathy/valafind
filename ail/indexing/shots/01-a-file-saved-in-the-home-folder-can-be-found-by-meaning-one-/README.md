# Indexing · a file saved in the home folder can be found by meaning, one in a skipped folder cannot

✅ **Holds.** After both files were saved and the footer read "Up to date", searching "breakfast with syrup" shows "1 result · 813 ms". The only result is pancakes.txt in ~/Recipes (match 0.72). The copy in ~/code/app/node_modules is not listed.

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
- ~/code/app/node_modules/pancakes.txt with the same contents

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Recipes/pancakes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Recipes/pancakes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Pancakes: mix flour, eggs and milk, the…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Pancakes: mix flour, eggs and milk, the…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “code/app/node_modules/pancakes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “code/app/node_modules/pancakes.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 3 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 3 s">

7. before: wait 2 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a file saved in the home folder can be found by meaning, one in a skipped folder cannot: the final screen">
