# LauncherMessages · the hint

✅ **Holds.** With the model ready (an earlier search answered) and the question blank, the list shows "Search your files by meaning", "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer." and "Summon Valafind from anywhere with Ctrl+Alt+Space."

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
- a search for "lease deposit" to check that the model was ready, then deleted so the question was blank

**Steps** (3)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “lease deposit” into “Search files by meaning”">

3. after: press Control+a on “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press Control+a on “Search files by meaning”">

**The screen it ended on**, after: press Delete on “Search files by meaning”

<img src="final.png" width="512" alt="the hint: the final screen">
