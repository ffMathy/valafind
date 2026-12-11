# DetailsPane · no pane without results

✅ **Holds.** With the hint (empty query) and now with "No matching files" (query "zqxjv wkfpt glorbnax", "0 results"), there is no details pane: no "Match", "Why it matched", "Preview", "Open", "Show in Files" or "Copy Path" anywhere. The list card stretches the full width of the window (x 38 to 986).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no pane without results
When the hint or "No matching files" is shown
Then there is no pane, and the list fills the width
```

**Test data**

- typed “zqxjv wkfpt glorbnax” into “Search files by meaning”

**Steps** (2)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “zqxjv wkfpt glorbnax” into “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “zqxjv wkfpt glorbnax” into “Search files by meaning”">

2. before: wait 2 s<br>
   <img src="step-02.png" width="320" alt="step 2: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="no pane without results: the final screen">
