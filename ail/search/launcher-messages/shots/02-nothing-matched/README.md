# LauncherMessages · nothing matched

✅ **Holds.** With the Images filter chosen (highlighted) and "tractor parts for the workshop" searched, the list shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files." The heading row above it still reads "0 results · 405 ms", the "0 results · … ms" form the spec describes.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing matched
Given no indexed file passes the chosen filters
When the user searches
Then the list shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files."
And the heading row still reads "0 results · 1 ms" or so
```

**Test data**

- typed “tractor parts for the workshop” into “Search files by meaning”

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Images”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Images”">

3. 👁 watched, 0.5 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after type “tractor parts for the workshop” into “Search files by meaning”">

4. 👁 watched, 1 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after type “tractor parts for the workshop” into “Search files by meaning”">

5. 👁 watched, 1.6 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.6 s after type “tractor parts for the workshop” into “Search files by meaning”">

6. 👁 watched, wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, wait 3 s">

**The screen it ended on**, after: type “tractor parts for the workshop” into “Search files by meaning”

<img src="final.png" width="512" alt="nothing matched: the final screen">
