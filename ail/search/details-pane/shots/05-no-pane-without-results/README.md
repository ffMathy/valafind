# DetailsPane · no pane without results

✅ **Holds.** With "No matching files" shown (0 results), there is no details pane: no Match, Why it matched, Preview or Open/Show in Files/Copy Path buttons, and the list card fills the full content width (about 133 to 891 in a window from 122 to 902). The hint state on the first screen, before typing, also had no pane and the same full-width card.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no pane without results
When the hint or "No matching files" is shown
Then there is no pane, and the list fills the width
```

**Test data**

- typed “zxqv wobblefrotz 99817” into “Search files by meaning”

**Steps** (1)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

**The screen it ended on**, after: type “zxqv wobblefrotz 99817” into “Search files by meaning”

<img src="final.png" width="512" alt="no pane without results: the final screen">
