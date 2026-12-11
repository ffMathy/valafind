# DetailsPane · no pane without results

✅ **Holds.** With the nonsense query "zqxjvw kplmnrt wqzx" the app shows "0 results" and "No matching files" in a white card that fills the full width of the window, with no details pane beside it (no file name, "Match", "Preview" or "Open"/"Show in Files"/"Copy Path" buttons). Earlier, with the empty search box showing the hint, there was also no pane and the list filled the width.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: no pane without results
When the hint or "No matching files" is shown
Then there is no pane, and the list fills the width
```

**Test data**

- typed “zqxjvw kplmnrt wqzx” into “Search files by meaning”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zqxjvw kplmnrt wqzx” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zqxjvw kplmnrt wqzx” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="no pane without results: the final screen">
