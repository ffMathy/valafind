# SearchFiles · the results come best first, with their count and the time the search took

✅ **Holds.** The heading row reads "Best matches by meaning" on the left and "2 results · 355 ms" on the right. Each result shows its match score: lease.txt 0.79 first, then sort.py 0.52, so the scores go down the list.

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
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    for i in ra…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/lease.txt: a lease sentence about a deposit of three months' rent, 36,000 kr
- ~/Documents/sort.py: a bubble sort function

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The tenant pays a deposit equal to thre…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

5. before: type “def bubble_sort(items):
    for i in ra…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “def bubble_sort(items):
    for i in ra…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “how much was the deposit for the apartm…” into “Search files by meaning”">

8. 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

9. 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

10. 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="the results come best first, with their count and the time the search took: the final screen">
