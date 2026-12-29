# ActOnResult · Enter with no results does nothing

✅ **Holds.** With "No matching files" and "0 results" shown, Enter was pressed once in the search box. Over the next 4 s and on the screen now, the Valafind launcher stays open with "zebra quantum lighthouse" still in the search box and "No matching files" still shown, and no other app window appeared (only Valafind and the desktop panel are listed).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter with no results does nothing
Given "No matching files" is shown
When the user presses Enter
Then nothing is opened and the launcher stays open
```

**Test data**

- typed “zebra quantum lighthouse” into “Search files by meaning”
- a search for "zebra quantum lighthouse", which matches no files

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zebra quantum lighthouse” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zebra quantum lighthouse” into “Search files by meaning”">

3. after: wait 3 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 3 s">

4. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after press Enter on “Search files by meaning”">

5. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after press Enter on “Search files by meaning”">

6. 👁 watched, 3.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after press Enter on “Search files by meaning”">

7. 👁 watched, 4 s after press Enter on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter with no results does nothing: the final screen">
