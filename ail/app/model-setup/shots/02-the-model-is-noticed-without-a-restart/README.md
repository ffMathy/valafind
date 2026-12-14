# ModelSetup · the model is noticed without a restart

✅ **Holds.** Before the install the launcher showed "EmbeddingGemma 2 model not installed" (screens 1–2). The tool installed the model into data/models/embeddinggemma-2 without restarting Valafind. By screen 3 (6.1 s) it showed "Loading EmbeddingGemma 2…", and by screen 4 (8.1 s) it showed "Search your files by meaning" in place of the card. That is within about ten seconds, with no restart.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the model is noticed without a restart
Given the launcher shows "EmbeddingGemma 2 model not installed"
When the model is put into the folder the launcher names
Then within about ten seconds the launcher shows "Search your files by meaning" instead
```

**Test data**

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “without the model, as on its first start” into “How it starts: as normal, without the m…”
- chose “Install the model while Valafind runs” in “Tool to run”
- Valafind restarted without the model, as on its first start with an empty data folder
- the model installed into data/models/embeddinggemma-2 while Valafind ran

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “without the model, as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “without the model, as on its first start” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 3 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 3 s">

6. after: choose “Install the model while Valafind runs” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Install the model while Valafind runs” in “Tool to run”">

7. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2.1 s after click “Run tool”">

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6.1 s after click “Run tool”">

10. 👁 watched, 8.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 8.1 s after click “Run tool”">

11. 👁 watched, 10 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 10 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the model is noticed without a restart: the final screen">
