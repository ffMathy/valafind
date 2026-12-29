# ModelSetup · without the model the launcher shows the command that installs it

✅ **Holds.** After a first start without the model and with an empty data folder, the launcher opened with "EmbeddingGemma 2 model not installed" and the exact body text "This build of Valafind comes without the model and does not download it by itself. Install it once by running this command in a terminal:". It shows the command "bash '/home/user/valafind/src/Valafind.App/bin/Release/net10.0/tools/fetch-model.sh' ..." with a copy button, and under "It installs into:" the folder /home/user/valafind/.ail/desktop/0/state/data/models/embeddinggemma-2 with a copy button. A "Check again" button is shown, and the index panel says "Model unavailable".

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

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “without the model, as on its first start” into “How it starts: as normal, without the m…”
- Valafind restarted without the model, as on its first start with an empty data folder

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “without the model, as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “without the model, as on its first start” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

**The screen it ended on**, after: wait 8 s

<img src="final.png" width="512" alt="without the model the launcher shows the command that installs it: the final screen">
