# SearchFiles · the results come best first, with their count and the time the search took

✅ **Holds.** After searching, the heading row reads "Best matches by meaning" on the left and "3 results · 259 ms" on the right. The three results each show a match score, going down the list: lease.txt 0.75, budget.md 0.59, sort.py 0.52.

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
- typed “Lease agreement for the apartment. The …” into “Contents”
- typed “Documents/budget.md” into “Path in the home folder, such as Docume…”
- typed “Quarterly budget meeting. We agreed to …” into “Contents”
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    for i in ra…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- Documents/lease.txt: a lease agreement stating a deposit of three months' rent, 36,000 kr
- Documents/budget.md: notes from a quarterly budget meeting about cutting the travel budget
- Documents/sort.py: a bubble sort function in Python

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the apartment. The …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the apartment. The …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/budget.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/budget.md” into “Path in the home folder, such as Docume…”">

6. after: type “Quarterly budget meeting. We agreed to …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Quarterly budget meeting. We agreed to …” into “Contents”">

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

11. 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

12. 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

13. 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**, after: type “how much was the deposit for the apartm…” into “Search files by meaning”

<img src="final.png" width="512" alt="the results come best first, with their count and the time the search took: the final screen">
