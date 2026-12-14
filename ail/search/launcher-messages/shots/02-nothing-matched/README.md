# LauncherMessages · nothing matched

✅ **Holds.** With the Slides filter chosen and the question "quarterly budget for the garden project", the list shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files." The heading row above it still reads "0 results · 1 ms".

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

- typed “quarterly budget for the garden project” into “Search files by meaning”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “quarterly budget for the garden project” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “quarterly budget for the garden project” into “Search files by meaning”">

**The screen it ended on**, after: click “Slides”

<img src="final.png" width="512" alt="nothing matched: the final screen">
