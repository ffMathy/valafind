# LauncherMessages · nothing matched

✅ **Holds.** With the Mail filter chosen and the question "the invoice from the plumber" searched, the list shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files.". The heading row above it still reads "0 results · 1151 ms", which is the 0-results-with-timing row the scenario expects.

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

- typed “the invoice from the plumber” into “Search files by meaning”

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Mail”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Mail”">

3. after: type “the invoice from the plumber” into “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “the invoice from the plumber” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="nothing matched: the final screen">
