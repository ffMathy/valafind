# ActOnResult · Enter with no results does nothing

✅ **Holds.** Before the press the launcher showed "No matching files" and "0 results". For 3 s after pressing Enter it stayed open, still showing "No matching files" and the question. The desktop shows only the Valafind and xfce4-panel windows, so nothing was opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter with no results does nothing
Given "No matching files" is shown
When the user presses Enter
Then nothing is opened and the launcher stays open
```

**Test data**

- typed “zxqv purple submarine invoice from mars…” into “Search files by meaning”

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zxqv purple submarine invoice from mars…” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zxqv purple submarine invoice from mars…” into “Search files by meaning”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

4. 👁 watched, 1.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after press Enter on “Search files by meaning”">

5. 👁 watched, 2.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after press Enter on “Search files by meaning”">

6. 👁 watched, 3.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter with no results does nothing: the final screen">
