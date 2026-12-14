# ModelSetup · the model is noticed without a restart

✅ **Holds.** The launcher first showed "EmbeddingGemma 2 model not installed". I ran the tool that installs the model into data/models/embeddinggemma-2 while Valafind runs; the tool's status confirms Valafind was not restarted. Within about 4.6 s the launcher showed "Loading EmbeddingGemma 2…". By 6.1 s it showed "Search your files by meaning" instead, and the current screen still shows it, well within ten seconds.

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
- the model then installed into data/models/embeddinggemma-2 while Valafind ran

**Steps** (12)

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

7. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.5 s after click “Run tool”">

8. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after click “Run tool”">

9. 👁 watched, 4.6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.6 s after click “Run tool”">

10. 👁 watched, 6.1 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6.1 s after click “Run tool”">

11. 👁 watched, 7.5 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 7.5 s after click “Run tool”">

12. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 9 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the model is noticed without a restart: the final screen">
