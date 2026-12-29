# DetailsPane · no pane without results

✅ **Holds.** With the search "tractor parts for the workshop" the launcher shows "No matching files" and "0 results". There is no details pane (no Match, Why it matched, Preview, Open, Show in Files or Copy Path), and the list card fills the window's width, from about x=133 to x=891. The hint on the first screen, before typing, also had no pane and a full-width list.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no pane without results
When the hint or "No matching files" is shown
Then there is no pane, and the list fills the width
```

**Test data**

- typed “tractor parts for the workshop” into “Search files by meaning”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “tractor parts for the workshop” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="no pane without results: the final screen">
