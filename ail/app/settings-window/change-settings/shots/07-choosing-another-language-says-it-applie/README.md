# ChangeSettings · choosing another language says it applies at the next start

✅ **Holds.** After choosing "Deutsch", the Language box reads "Deutsch" and "Takes effect the next time Valafind starts." appears directly under "Language", in English, as does the rest of the settings window.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing another language says it applies at the next start
When the user chooses "Deutsch" as the language
Then "Takes effect the next time Valafind starts." appears under "Language", still in English
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. 👁 watched, 0.5 s after click “Index status and preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 0.5 s after click “Index status and preferences”">

4. 👁 watched, 1 s after click “Index status and preferences”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Index status and preferences”">

5. 👁 watched, 1.5 s after click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.5 s after click “Index status and preferences”">

6. 👁 watched, click “Index status and preferences”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, click “Index status and preferences”">

7. 👁 watched, 1 s after click “Index status and preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after click “Index status and preferences”">

8. 👁 watched, 2 s after click “Index status and preferences”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after click “Index status and preferences”">

9. 👁 watched, click “Page down”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, click “Page down”">

10. after: click “Index status and preferences”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Index status and preferences”">

11. 👁 watched, 0.5 s after click “Language”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Language”">

12. 👁 watched, 1 s after click “Language”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Language”">

13. 👁 watched, 1.6 s after click “Language”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.6 s after click “Language”">

14. after: click “Language”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Language”">

15. 👁 watched, 0.5 s after click “Deutsch”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after click “Deutsch”">

16. 👁 watched, 1 s after click “Deutsch”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Deutsch”">

17. 👁 watched, 1.5 s after click “Deutsch”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “Deutsch”">

**The screen it ended on**, after: click “Deutsch”

<img src="final.png" width="512" alt="choosing another language says it applies at the next start: the final screen">
