# ChangeSettings · choosing another language says it applies at the next start

✅ **Holds.** After choosing "Deutsch", the Language combobox reads "Deutsch" and directly under it the app shows "Takes effect the next time Valafind starts.", still in English.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing another language says it applies at the next start
When the user chooses "Deutsch" as the language
Then "Takes effect the next time Valafind starts." appears under "Language", still in English
```

**Test data**

- chose “Deutsch” in “Language”

**Steps** (4)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: scroll to “Pause indexing on battery power”<br>
   <img src="step-02.png" width="320" alt="step 2: before: scroll to “Pause indexing on battery power”">

3. before: click “Language”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Language”">

4. before: click “Deutsch”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Deutsch”">

**The screen it ended on**

<img src="final.png" width="480" alt="choosing another language says it applies at the next start: the final screen">
