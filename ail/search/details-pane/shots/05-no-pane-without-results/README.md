# DetailsPane · no pane without results

✅ **Holds.** With "zebra migration" searched, the launcher shows "No matching files" and "0 results", with no details pane (no Match, Preview, or Open/Show in Files/Copy Path buttons), and the list card fills the window's width from margin to margin. The hint state on the first screen, before the search, likewise had no pane and a full-width list card.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no pane without results
When the hint or "No matching files" is shown
Then there is no pane, and the list fills the width
```

**Test data**

- typed “zebra migration” into “Search files by meaning”

**Steps** (1)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

**The screen it ended on**, after: type “zebra migration” into “Search files by meaning”

<img src="final.png" width="512" alt="no pane without results: the final screen">
