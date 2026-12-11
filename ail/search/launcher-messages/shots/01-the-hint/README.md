# LauncherMessages · the hint

✅ **Holds.** The search box is blank and the status reads "Up to date". The list's card shows "Search your files by meaning", then "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer.", then "Summon Valafind from anywhere with Ctrl+Alt+Space.", which is exactly what the scenario requires.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the hint
Given the model is ready
When the question is blank
Then the list shows "Search your files by meaning", "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer." and "Summon Valafind from anywhere with Ctrl+Alt+Space."
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="480" alt="the hint: the final screen">
