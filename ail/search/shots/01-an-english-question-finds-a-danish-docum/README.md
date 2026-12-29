# SearchFiles · an English question finds a Danish document

✅ **Holds.** After searching for "how much was the deposit for the apartment", the list under "Best matches by meaning" shows "scan_0042.txt" first with score 0.75 and the Danish sentence as its excerpt, above "sort.py" with 0.52.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an English question finds a Danish document
Given a file "scan_0042.txt" in Danish: "Lejer betaler et depositum svarende til tre måneders husleje, i alt 36.000 kr."
When the user searches for "how much was the deposit for the apartment"
Then "scan_0042.txt" is the first result, under "Best matches by meaning"
```

**Test data**

- typed “Documents/scan_0042.txt” into “Path in the home folder, such as Docume…”
- typed “Lejer betaler et depositum svarende til…” into “Contents”
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(items):
    n = len(ite…” into “Contents”
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- a file ~/Documents/scan_0042.txt with "Lejer betaler et depositum svarende til tre måneders husleje, i alt 36.000 kr."
- a second file ~/Documents/sort.py with a bubble sort, so that being first means something

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lejer betaler et depositum svarende til…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lejer betaler et depositum svarende til…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

6. after: type “def bubble_sort(items):
    n = len(ite…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “def bubble_sort(items):
    n = len(ite…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

10. 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

11. 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**, after: type “how much was the deposit for the apartm…” into “Search files by meaning”

<img src="final.png" width="512" alt="an English question finds a Danish document: the final screen">
