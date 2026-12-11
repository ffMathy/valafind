# SearchFiles · every indexed file is listed, however weak the match

✅ **Holds.** Under "Best matches by meaning" (2 results · 576 ms), lease.txt is listed first with 0.78. sort.py, the bubble sort, is listed below it with a lower score of 0.52.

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
- typed “Apartment lease agreement. The tenant p…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/sort.py containing a bubble_sort function
- ~/Documents/lease.txt: an apartment lease about a deposit of three months' rent, 36,000 kr

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

3. after: type “def bubble_sort(items):
    n = len(ite…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def bubble_sort(items):
    n = len(ite…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Apartment lease agreement. The tenant p…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Apartment lease agreement. The tenant p…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="every indexed file is listed, however weak the match: the final screen">
