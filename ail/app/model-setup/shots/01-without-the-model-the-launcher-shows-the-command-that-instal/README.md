# ModelSetup · without the model the launcher shows the command that installs it

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: without the model the launcher shows the command that installs it
Given a build without the model, started for the first time with an empty data folder
Then the launcher opens with "EmbeddingGemma 2 model not installed"
And it says "This build of Valafind comes without the model and does not download it by itself. Install it once by running this command in a terminal:"
And it shows a command that starts with "bash" and names fetch-model.sh, with a copy button
And under "It installs into:" the folder models/embeddinggemma-2 in Valafind's data folder, with a copy button
And a "Check again" button
And the index panel says "Model unavailable"
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="646" alt="without the model the launcher shows the command that installs it: the final screen">
