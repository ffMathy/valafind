# SearchFiles · the results come best first, with their count and the time the search took

✅ **Holds.** Heading row reads "Best matches by meaning" on the left and "2 results · 461 ms" on the right; each result shows its score (lease.txt 0.76, then sort.py 0.52), descending down the list.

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
- typed “Lease agreement. The tenant pays a depo…” into “Contents”
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    for i in ra…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/lease.txt: a lease about a deposit of three months' rent, 36,000 kr
- ~/Documents/sort.py: a bubble sort function

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement. The tenant pays a depo…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement. The tenant pays a depo…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

6. after: type “def bubble_sort(items):
    for i in ra…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “def bubble_sort(items):
    for i in ra…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="the results come best first, with their count and the time the search took: the final screen">
