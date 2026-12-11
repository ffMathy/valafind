# WhatGetsIndexed · a file saved anywhere in the home folder is found

✅ **Holds.** The search "blueberry pancakes recipe" lists "pancakes-k7q2.txt" with the location "~/Recipes/k7q2 · Today 00:52" and the snippet "a recipe for blueberry pancakes". The details pane shows the same file under "~/Recipes/k7q2".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file saved anywhere in the home folder is found
Given a file "Recipes/<id>/pancakes-<id>.txt" in the home folder that says "a recipe for blueberry pancakes"
When the user searches for "blueberry pancakes recipe"
Then the launcher lists "pancakes-<id>.txt" under "~/Recipes/<id>"
```

**Test data**

- typed “Recipes/k7q2/pancakes-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “a recipe for blueberry pancakes” into “Contents”
- typed “blueberry pancakes recipe” into “Search files by meaning”
- a text file ~/Recipes/k7q2/pancakes-k7q2.txt saying "a recipe for blueberry pancakes", saved with the desktop tool

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Recipes/k7q2/pancakes-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Recipes/k7q2/pancakes-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “a recipe for blueberry pancakes” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “a recipe for blueberry pancakes” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “blueberry pancakes recipe” into “Search files by meaning”">

5. 👁 watched, 1.1 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.1 s after type “blueberry pancakes recipe” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2.1 s after type “blueberry pancakes recipe” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3.1 s after type “blueberry pancakes recipe” into “Search files by meaning”">

8. 👁 watched, wait 5 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, wait 5 s">

9. before: type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “blueberry pancakes recipe” into “Search files by meaning”">

10. 👁 watched, 1.1 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.1 s after type “blueberry pancakes recipe” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “blueberry pancakes recipe” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 2.1 s after type “blueberry pancakes recipe” into “Search files by meaning”">

12. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, type “” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a file saved anywhere in the home folder is found: the final screen">
