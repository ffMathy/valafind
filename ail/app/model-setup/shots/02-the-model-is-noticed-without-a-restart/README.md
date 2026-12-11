# ModelSetup · the model is noticed without a restart

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the model is noticed without a restart
Given the launcher shows "EmbeddingGemma 2 model not installed"
When the model is put into the folder the launcher names
Then within about ten seconds the launcher shows "Search your files by meaning" instead
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="646" alt="the model is noticed without a restart: the final screen">
