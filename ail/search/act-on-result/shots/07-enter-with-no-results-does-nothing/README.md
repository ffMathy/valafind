# ActOnResult · Enter with no results does nothing

✅ **Holds.** "No matching files" (0 results) was shown and Enter was pressed in the search box. Over the 2 s watched afterwards, the Valafind window stayed open with the same empty state. No other window appeared: the desktop still shows only Valafind and xfce4-panel, so nothing was opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter with no results does nothing
Given "No matching files" is shown
When the user presses Enter
Then nothing is opened and the launcher stays open
```

**Test data**

- typed “zqxjvwk plorf grimbleshanks” into “Search files by meaning”

**Steps** (6)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: wait 2 s<br>
   <img src="step-01.png" width="320" alt="step 1: before: wait 2 s">

2. before: press Enter on “Search files by meaning”<br>
   <img src="step-02.png" width="320" alt="step 2: before: press Enter on “Search files by meaning”">

3. 👁 watched, 0.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-03.png" width="320" alt="step 3: 👁 watched, 0.5 s after press Enter on “Search files by meaning”">

4. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: 👁 watched, 1 s after press Enter on “Search files by meaning”">

5. 👁 watched, 1.5 s after press Enter on “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.5 s after press Enter on “Search files by meaning”">

6. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after press Enter on “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="Enter with no results does nothing: the final screen">
