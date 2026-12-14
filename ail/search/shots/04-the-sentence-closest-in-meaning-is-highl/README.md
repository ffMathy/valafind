# SearchFiles · the sentence closest in meaning is highlighted

✅ **Holds.** Under "Why it matched" for budget.md, the whole sentence "We agreed to cut the travel budget by twenty percent next quarter." is highlighted in light blue, from "We" to "quarter.". The heading "# Quarterly budget meeting" and the sentence "Marketing keeps its spend, but the conference booth is cancelled." are not highlighted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the sentence closest in meaning is highlighted
Given a file "budget.md" with "# Quarterly budget meeting", "We agreed to cut the travel budget by twenty percent next quarter." and "Marketing keeps its spend, but the conference booth is cancelled."
When the user searches for "the travel budget was cut"
Then under "Why it matched" the whole sentence "We agreed to cut the travel budget by twenty percent next quarter." is highlighted
And neither the heading nor the sentence about marketing is
```

**Test data**

- typed “Documents/budget.md” into “Path in the home folder, such as Docume…”
- typed “# Quarterly budget meeting

We agreed t…” into “Contents”
- typed “the travel budget was cut” into “Search files by meaning”
- ~/Documents/budget.md with the three lines: "# Quarterly budget meeting", "We agreed to cut the travel budget by twenty percent next quarter.", "Marketing keeps its spend, but the conference booth is cancelled."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/budget.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/budget.md” into “Path in the home folder, such as Docume…”">

3. after: type “# Quarterly budget meeting

We agreed t…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “# Quarterly budget meeting

We agreed t…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “the travel budget was cut” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after type “the travel budget was cut” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after type “the travel budget was cut” into “Search files by meaning”">

**The screen it ended on**, after: type “the travel budget was cut” into “Search files by meaning”

<img src="final.png" width="512" alt="the sentence closest in meaning is highlighted: the final screen">
