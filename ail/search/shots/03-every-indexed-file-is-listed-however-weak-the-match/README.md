# SearchFiles · every indexed file is listed, however weak the match

✅ **Holds.** Under "Best matches by meaning" ("2 results · 306 ms"), "lease.txt" is listed first with a score of 0.78. "sort.py" (the bubble sort) is also listed, below the lease, with a lower score of 0.52.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: every indexed file is listed, however weak the match
Given a file "sort.py" with a bubble sort, and a lease about a deposit
When the user searches for "how much was the deposit for the apartment"
Then "sort.py" is listed too, below the lease, with a lower score
```

**Test data**

- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    n = len(ite…” into “Contents”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the apartment at El…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/sort.py: a bubble_sort function
- ~/Documents/lease.txt: a lease for the apartment at Elm Street 12 with a deposit of three months' rent, 36,000 kr

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

2. before: type “def bubble_sort(items):
    n = len(ite…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “def bubble_sort(items):
    n = len(ite…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Lease agreement for the apartment at El…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Lease agreement for the apartment at El…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 3 s">

9. before: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “how much was the deposit for the apartm…” into “Search files by meaning”">

10. 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

11. 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

12. 👁 watched, 3.1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 3.1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="every indexed file is listed, however weak the match: the final screen">
