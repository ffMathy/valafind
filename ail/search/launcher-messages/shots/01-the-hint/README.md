# LauncherMessages · the hint

✅ **Holds.** With the model ready (it had answered a search with "0 results · 300 ms") and the question box blank, the list shows "Search your files by meaning", "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer." and "Summon Valafind from anywhere with Ctrl+Alt+Space."

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the hint
Given the model is ready
When the question is blank
Then the list shows "Search your files by meaning", "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer." and "Summon Valafind from anywhere with Ctrl+Alt+Space."
```

**Test data**

- typed “lease deposit” into “Search files by meaning”
- a search for "lease deposit", answered with 0 results, to show the model was ready, then cleared

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 1 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 1 s after type “lease deposit” into “Search files by meaning”">

3. 👁 watched, 2 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 2 s after type “lease deposit” into “Search files by meaning”">

4. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, type “” into “Search files by meaning”">

5. 👁 watched, 1 s after type “” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after type “” into “Search files by meaning”">

6. 👁 watched, 2 s after type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after type “” into “Search files by meaning”">

7. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, press Control+a on “Search files by meaning”">

8. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “lease deposit” into “Search files by meaning”">

9. 👁 watched, 0.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after press Backspace on “Search files by meaning”">

10. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

11. 👁 watched, 1.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after press Backspace on “Search files by meaning”">

12. 👁 watched, 2.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after press Backspace on “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="the hint: the final screen">
