# WhatGetsIndexed · a file saved anywhere in the home folder is found

✅ **Holds.** After searching for "blueberry pancakes recipe", the launcher shows 1 result: "pancakes-k7m2.txt" under "~/Recipes/k7m2 · Today 08:09", with the snippet "a recipe for blueberry pancakes".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file saved anywhere in the home folder is found
Given a file "Recipes/<id>/pancakes-<id>.txt" in the home folder that says "a recipe for blueberry pancakes"
When the user searches for "blueberry pancakes recipe"
Then the launcher lists "pancakes-<id>.txt" under "~/Recipes/<id>"
```

**Test data**

- typed “Recipes/k7m2/pancakes-k7m2.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- a text file ~/Recipes/k7m2/pancakes-k7m2.txt that says "a recipe for blueberry pancakes" (id k7m2)

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Recipes/k7m2/pancakes-k7m2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Recipes/k7m2/pancakes-k7m2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “a recipe for blueberry pancakes” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after type “blueberry pancakes recipe” into “Search files by meaning”">

6. 👁 watched, 2 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after type “blueberry pancakes recipe” into “Search files by meaning”">

7. 👁 watched, 3 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after type “blueberry pancakes recipe” into “Search files by meaning”">

8. 👁 watched, 4 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after type “blueberry pancakes recipe” into “Search files by meaning”">

9. 👁 watched, 5 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5 s after type “blueberry pancakes recipe” into “Search files by meaning”">

10. 👁 watched, 6 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6 s after type “blueberry pancakes recipe” into “Search files by meaning”">

**The screen it ended on**, after: type “blueberry pancakes recipe” into “Search files by meaning”

<img src="final.png" width="512" alt="a file saved anywhere in the home folder is found: the final screen">
