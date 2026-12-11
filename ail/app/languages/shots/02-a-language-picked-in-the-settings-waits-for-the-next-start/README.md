# Languages · a language picked in the settings waits for the next start

❌ **Does not hold.** not decided after 30 actions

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

**Steps** (17)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: wait 1.5 s<br>
   <img src="step-02.png" width="320" alt="step 2: before: wait 1.5 s">

3. before: scroll to “Pause indexing on battery power”<br>
   <img src="step-03.png" width="320" alt="step 3: before: scroll to “Pause indexing on battery power”">

4. before: choose “Deutsch” in “Language”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Deutsch” in “Language”">

5. before: click “Deutsch”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Deutsch”">

6. before: click “Save”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Save”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: wait 1 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1 s">

9. before: wait 1.5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1.5 s">

10. before: press PageDown on “Pause indexing on battery power”<br>
   <img src="step-10.png" width="320" alt="step 10: before: press PageDown on “Pause indexing on battery power”">

11. before: click “Language”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Language”">

12. before: click “Deutsch”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Deutsch”">

13. before: click “Language”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Language”">

14. before: click “Deutsch”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Deutsch”">

15. before: click “Language”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Language”">

16. before: click “Deutsch”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Deutsch”">

17. before: click “Language”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Language”">

**The screen it ended on**

<img src="final.png" width="480" alt="a language picked in the settings waits for the next start: the final screen">
