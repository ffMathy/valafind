# Languages · a language picked in the settings waits for the next start

✅ **Holds.** With "Deutsch" picked, the settings window showed the hint "Takes effect the next time Valafind starts." before Save. After Save the settings window stayed in English until it closed, and the launcher, brought back in the same running app without a restart, is still in English ("Describe what you are looking for", "Best matches by meaning", "All", "Documents", "Any time", "Up to date").

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a language picked in the settings waits for the next start
Given Valafind shows English
When the user picks "Deutsch" and saves
Then the open windows stay in English, the hint having said "Takes effect the next time Valafind starts."
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--toggle” into “Options, such as --toggle”
- the language setting changed from "System default" to "Deutsch" and saved, without restarting Valafind

**Steps** (20)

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

7. 👁 watched, 0.6 s after click “Save”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.6 s after click “Save”">

8. 👁 watched, 1 s after click “Save”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Save”">

9. 👁 watched, 1.5 s after click “Save”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Save”">

10. 👁 watched, 2 s after click “Save”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Save”">

11. 👁 watched, 2.5 s after click “Save”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after click “Save”">

12. 👁 watched, choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, choose “Run Valafind from a terminal” in “Tool to run”">

13. after: click “Save”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Save”">

14. after: type “--toggle” into “Options, such as --toggle”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “--toggle” into “Options, such as --toggle”">

15. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Run tool”">

16. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Run tool”">

17. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Run tool”">

18. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Run tool”">

19. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “Run tool”">

20. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="a language picked in the settings waits for the next start: the final screen">
