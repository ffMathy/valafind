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

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: wait 1.5 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 1.5 s">

4. after: scroll to “Pause indexing on battery power”<br>
   <img src="step-04.png" width="512" alt="step 4: after: scroll to “Pause indexing on battery power”">

5. after: choose “Deutsch” in “Language”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Deutsch” in “Language”">

6. after: click “Deutsch”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Deutsch”">

7. after: click “Save”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Save”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: wait 1 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1 s">

10. after: wait 1.5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 1.5 s">

11. after: press PageDown on “Pause indexing on battery power”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press PageDown on “Pause indexing on battery power”">

12. after: click “Language”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Language”">

13. after: click “Deutsch”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Deutsch”">

14. after: click “Language”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Language”">

15. after: click “Deutsch”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Deutsch”">

16. after: click “Language”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Language”">

17. after: click “Deutsch”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Deutsch”">

**The screen it ended on**, after: click “Language”

<img src="final.png" width="512" alt="a language picked in the settings waits for the next start: the final screen">
