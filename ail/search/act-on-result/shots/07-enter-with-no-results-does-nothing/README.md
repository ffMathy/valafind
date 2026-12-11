# ActOnResult · Enter with no results does nothing

✅ **Holds.** With "No matching files" and "0 results" shown, pressing Enter once left the Valafind launcher open, unchanged, for the 3 s watched. The desktop's tree still shows only the Valafind window and the xfce4-panel, so nothing was opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Enter with no results does nothing
Given "No matching files" is shown
When the user presses Enter
Then nothing is opened and the launcher stays open
```

**Test data**

- typed “zqxv blorptang wuffle” into “Search files by meaning”
- a search for the nonsense question "zqxv blorptang wuffle", which matches no file

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “zqxv blorptang wuffle” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “zqxv blorptang wuffle” into “Search files by meaning”">

3. after: wait 3 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 3 s">

4. 👁 watched, 1.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after press Enter on “Search files by meaning”">

5. 👁 watched, 2.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after press Enter on “Search files by meaning”">

6. 👁 watched, 3.1 s after press Enter on “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="Enter with no results does nothing: the final screen">
