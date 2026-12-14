# Languages · a language picked in the settings waits for the next start

✅ **Holds.** After picking "Deutsch" and pressing Save, the windows stayed in English: the tray menu and the reopened settings window ("Embedding model", "General", "Language", "Cancel", "Save"). The Language row shows the hint "Takes effect the next time Valafind starts." The drop-down now shows "English" only because I picked it again to look at the hint; that pick is not saved.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a language picked in the settings waits for the next start
Given Valafind shows English
When the user picks "Deutsch" and saves
Then the open windows stay in English, the hint having said "Takes effect the next time Valafind starts."
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Page down”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Page down”">

4. after: click “Language”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Language”">

5. after: click “Deutsch”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Deutsch”">

6. after: click “Save”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Save”">

7. after: click “Tray icon”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tray icon”">

8. after: click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Index status and preferences”">

9. after: click “Page down”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Page down”">

10. after: click “Language”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Language”">

**The screen it ended on**, after: click “English”

<img src="final.png" width="512" alt="a language picked in the settings waits for the next start: the final screen">
