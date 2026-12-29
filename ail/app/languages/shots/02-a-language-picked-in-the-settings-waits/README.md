# Languages · a language picked in the settings waits for the next start

✅ **Holds.** With "Deutsch" picked, the settings window showed the hint "Takes effect the next time Valafind starts." After Save the settings window was still in English until it closed, and the launcher, opened again without a restart, is still in English: "Describe what you are looking for", "Best matches by meaning", "All", "Documents", "Any time", "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a language picked in the settings waits for the next start
Given Valafind shows English
When the user picks "Deutsch" and saves
Then the open windows stay in English, the hint having said "Takes effect the next time Valafind starts."
```

**Test data**

- the settings' Language changed from "System default" to "Deutsch" and saved, with Valafind not restarted

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: click “Page down”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Page down”">

5. after: click “Language”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Language”">

6. after: click “Deutsch”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Deutsch”">

7. 👁 watched, 0.5 s after click “Save”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Save”">

8. 👁 watched, 1 s after click “Save”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Save”">

9. 👁 watched, 1.5 s after click “Save”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Save”">

10. 👁 watched, click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Tray icon”">

**The screen it ended on**, after: click “Save”

<img src="final.png" width="512" alt="a language picked in the settings waits for the next start: the final screen">
