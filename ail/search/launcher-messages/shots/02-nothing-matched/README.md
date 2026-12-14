# LauncherMessages · nothing matched

✅ **Holds.** With the Images filter on and the question "the lease where we negotiated the deposit" searched, the list's white card shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files." The heading row still reads "Best matches by meaning" with "0 results · 922 ms". The accessibility tree still lists the hint paragraphs, which the screenshot does not show.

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

- typed “the lease where we negotiated the depos…” into “Search files by meaning”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Images”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Images”">

**The screen it ended on**, after: type “the lease where we negotiated the depos…” into “Search files by meaning”

<img src="final.png" width="512" alt="nothing matched: the final screen">
