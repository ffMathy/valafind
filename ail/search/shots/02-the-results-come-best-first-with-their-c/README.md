# SearchFiles · the results come best first, with their count and the time the search took

✅ **Holds.** After searching, the heading row reads "Best matches by meaning" on the left and "3 results · 381 ms" on the right; three results are listed, each with its match score, going down the list: lease.txt 0.79, budget.txt 0.58, recipe.txt 0.54.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the results come best first, with their count and the time the search took
Given some indexed files
When the user searches for anything
Then the heading row reads "Best matches by meaning" on the left and "… results · … ms" on the right
And each result shows its match score, and the scores go down the list
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a deposit of three mont…” into “Contents”
- typed “Documents/budget.txt” into “Path in the home folder, such as Docume…”
- typed “Quarterly budget meeting. We agreed to …” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Pancake recipe: whisk two eggs with mil…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/lease.txt: a sentence about a tenant's deposit of three months rent, 36,000 kr
- ~/Documents/budget.txt: a quarterly budget meeting that cut the travel budget by twenty percent
- ~/Documents/recipe.txt: a pancake recipe

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit of three mont…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit of three mont…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/budget.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Quarterly budget meeting. We agreed to …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Quarterly budget meeting. We agreed to …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Pancake recipe: whisk two eggs with mil…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Pancake recipe: whisk two eggs with mil…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="the results come best first, with their count and the time the search took: the final screen">
