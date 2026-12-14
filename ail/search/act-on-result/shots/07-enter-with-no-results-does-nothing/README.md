# ActOnResult · Enter with no results does nothing

✅ **Holds.** With "No matching files" and "0 results" shown, pressing Enter in the search box changed nothing across 3 s of watched screens. The Valafind window is still open with the same query and empty list, and no other window appeared on the desktop: only Valafind and the xfce4-panel are present, so nothing was opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter with no results does nothing
Given "No matching files" is shown
When the user presses Enter
Then nothing is opened and the launcher stays open
```

**Test data**

- typed “zqxjvw kplmrt” into “Search files by meaning”

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zqxjvw kplmrt” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zqxjvw kplmrt” into “Search files by meaning”">

3. 👁 watched, 1.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1.1 s after press Enter on “Search files by meaning”">

4. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 2 s after press Enter on “Search files by meaning”">

5. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 3 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter with no results does nothing: the final screen">
