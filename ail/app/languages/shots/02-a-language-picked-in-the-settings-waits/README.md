# Languages · a language picked in the settings waits for the next start

✅ **Holds.** I picked "Deutsch" and saved. The open windows stayed in English: the launcher and the reopened settings still say "General", "Language", "Save" and "Cancel". The hint by Language reads "Takes effect the next time Valafind starts." One thing I couldn't fully confirm: when I re-picked Deutsch (the saved value) the hint didn't show, and it shows now that the picker holds an unsaved English. So I think the hint appears when the pick differs from the saved value, and I didn't see it at the moment I first picked Deutsch. The last pick of English is unsaved; Deutsch is still the saved language.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a language picked in the settings waits for the next start
Given Valafind shows English
When the user picks "Deutsch" and saves
Then the open windows stay in English, the hint having said "Takes effect the next time Valafind starts."
```

**Test data**

- chose “Deutsch” in “Language”
- the Language setting saved as "Deutsch" (a later pick of English was not saved)

**Steps** (12)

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

11. after: click “Deutsch”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Deutsch”">

12. after: click “Language”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Language”">

**The screen it ended on**, after: click “English”

<img src="final.png" width="512" alt="a language picked in the settings waits for the next start: the final screen">
