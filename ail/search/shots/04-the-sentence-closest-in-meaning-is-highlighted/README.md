# SearchFiles · the sentence closest in meaning is highlighted

✅ **Holds.** After the search, the result budget.md (0.83) is selected. Under "Why it matched" the whole sentence "We agreed to cut the travel budget by twenty percent next quarter." is highlighted. "# Quarterly budget meeting" and "Marketing keeps its spend, but the conference booth is cancelled." are not. At first only the question's words were highlighted, then the sentence replaced them a moment later.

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
We agreed to…” into “Contents”
- typed “the travel budget was cut” into “Search files by meaning”
- a file ~/Documents/budget.md with "# Quarterly budget meeting", "We agreed to cut the travel budget by twenty percent next quarter." and "Marketing keeps its spend, but the conference booth is cancelled."

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/budget.md” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/budget.md” into “Path in the home folder, such as Docume…”">

2. before: type “# Quarterly budget meeting
We agreed to…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “# Quarterly budget meeting
We agreed to…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “the travel budget was cut” into “Search files by meaning”">

5. 👁 watched, 1 s after type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “the travel budget was cut” into “Search files by meaning”">

6. 👁 watched, 2 s after type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after type “the travel budget was cut” into “Search files by meaning”">

7. 👁 watched, 3 s after type “the travel budget was cut” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after type “the travel budget was cut” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="the sentence closest in meaning is highlighted: the final screen">
