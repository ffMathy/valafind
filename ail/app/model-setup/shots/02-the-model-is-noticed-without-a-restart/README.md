# ModelSetup · the model is noticed without a restart

✅ **Holds.** The launcher showed "EmbeddingGemma 2 model not installed". After the model was put into the named folder (models/embeddinggemma-2) without restarting Valafind, the card changed to "Loading EmbeddingGemma 2…" and then, about 8 s after the click and about 5 s after the install was reported done, to "Search your files by meaning". "Check again" was not clicked and the launcher was not reopened.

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
- typed “without the model” into “How it starts: as normal, without the m…”
- chose “Install the model while Valafind runs” in “Tool to run”
- Valafind restarted without the model, using the desktop tool
- the model installed into data/models/embeddinggemma-2 of Valafind's data folder while Valafind was running

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “without the model” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “without the model” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: choose “Install the model while Valafind runs” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Install the model while Valafind runs” in “Tool to run”">

8. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Run tool”">

9. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after click “Run tool”">

10. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3 s after click “Run tool”">

11. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 4 s after click “Run tool”">

12. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 5.1 s after click “Run tool”">

13. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 6 s after click “Run tool”">

14. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 7 s after click “Run tool”">

15. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 8 s after click “Run tool”">

16. 👁 watched, 9 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 9 s after click “Run tool”">

17. 👁 watched, 10 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 10 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="the model is noticed without a restart: the final screen">
