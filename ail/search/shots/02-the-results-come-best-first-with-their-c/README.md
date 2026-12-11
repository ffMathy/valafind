# SearchFiles · the results come best first, with their count and the time the search took

✅ **Holds.** The heading row reads "Best matches by meaning" on the left and "2 results · 800 ms" on the right. Each result shows its match score, and the scores go down the list: recipe.txt 0.79, then lease.txt 0.50.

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
- typed “The tenant pays a deposit equal to thre…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “Pancakes: whisk two eggs with 300 ml of…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- typed “how do I make pancakes” into “Search files by meaning”
- ~/Documents/lease.txt: a lease saying the tenant pays a deposit of three months' rent, 36,000 kr
- ~/Documents/recipe.txt: a pancake recipe

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Pancakes: whisk two eggs with 300 ml of…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Pancakes: whisk two eggs with 300 ml of…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “how much was the deposit for the apartm…” into “Search files by meaning”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: type “how do I make pancakes” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “how do I make pancakes” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="the results come best first, with their count and the time the search took: the final screen">
