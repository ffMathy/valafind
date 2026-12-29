# ChangeSettings · choosing another language says it applies at the next start

✅ **Holds.** After choosing "Deutsch", the Language box reads "Deutsch" and "Takes effect the next time Valafind starts." appears directly under "Language", in English, as is the rest of the settings window. The hint was not there before the choice.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing another language says it applies at the next start
When the user chooses "Deutsch" as the language
Then "Takes effect the next time Valafind starts." appears under "Language", still in English
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: click “Index status and preferences”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Index status and preferences”">

5. after: click “Page down”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Page down”">

6. after: click “Language”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Language”">

**The screen it ended on**, after: click “Deutsch”

<img src="final.png" width="512" alt="choosing another language says it applies at the next start: the final screen">
