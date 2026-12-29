# SearchFiles · the results come best first, with their count and the time the search took

✅ **Holds.** After searching "how much was the deposit for the apartment", the heading row reads "Best matches by meaning" on the left and "3 results · 441 ms" on the right. Each result shows its match score, going down the list: lease.txt 0.80, budget.md 0.59, sort.py 0.52.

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
- typed “Documents/budget.md” into “Path in the home folder, such as Docume…”
- typed “We agreed to cut the travel budget by t…” into “Contents”
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    for i in ra…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/lease.txt: a sentence about a tenant's deposit of three months of rent, 36,000 kr.
- ~/Documents/budget.md: sentences about cutting the travel budget and marketing's spend
- ~/Documents/sort.py: a bubble sort function

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/budget.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/budget.md” into “Path in the home folder, such as Docume…”">

6. after: type “We agreed to cut the travel budget by t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “We agreed to cut the travel budget by t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

9. after: type “def bubble_sort(items):
    for i in ra…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “def bubble_sort(items):
    for i in ra…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="the results come best first, with their count and the time the search took: the final screen">
