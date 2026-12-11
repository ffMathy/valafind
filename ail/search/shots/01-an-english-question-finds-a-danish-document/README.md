# SearchFiles · an English question finds a Danish document

✅ **Holds.** After searching "how much was the deposit for the apartment", the heading reads "Best matches by meaning" with "1 result · 421 ms", and the first result listed is "scan_0042.txt" (~/Documents, score 0.75), showing the Danish sentence about the depositum.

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
- typed “how much was the deposit for the apartm…” into “Search files by meaning”
- ~/Documents/scan_0042.txt containing "Lejer betaler et depositum svarende til tre måneders husleje, i alt 36.000 kr."

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/scan_0042.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lejer betaler et depositum svarende til…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lejer betaler et depositum svarende til…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “how much was the deposit for the apartm…” into “Search files by meaning”">

5. 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2.1 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

7. 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after type “how much was the deposit for the apartm…” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="an English question finds a Danish document: the final screen">
