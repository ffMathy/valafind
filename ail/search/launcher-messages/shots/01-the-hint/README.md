# LauncherMessages · the hint

✅ **Holds.** With the model ready (an earlier search was answered) and the question box blank, the list shows "Search your files by meaning", "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer." and "Summon Valafind from anywhere with Ctrl+Alt+Space."

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the hint
Given the model is ready
When the question is blank
Then the list shows "Search your files by meaning", "Describe what you are looking for in your own words — “the lease where we negotiated the deposit”. Everything runs on this computer." and "Summon Valafind from anywhere with Ctrl+Alt+Space."
```

**Test data**

- typed “tractor parts” into “Search files by meaning”
- a search for "tractor parts" to see that the model is ready, then cleared so the question is blank

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. 👁 watched, 0.5 s after type “tractor parts” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: 👁 watched, 0.5 s after type “tractor parts” into “Search files by meaning”">

3. 👁 watched, 1 s after type “tractor parts” into “Search files by meaning”<br>
   <img src="step-03.png" width="512" alt="step 3: 👁 watched, 1 s after type “tractor parts” into “Search files by meaning”">

4. 👁 watched, 1.5 s after type “tractor parts” into “Search files by meaning”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.5 s after type “tractor parts” into “Search files by meaning”">

5. 👁 watched, 2 s after type “tractor parts” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after type “tractor parts” into “Search files by meaning”">

6. 👁 watched, 2.5 s after type “tractor parts” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.5 s after type “tractor parts” into “Search files by meaning”">

7. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, type “” into “Search files by meaning”">

8. 👁 watched, 0.5 s after type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after type “” into “Search files by meaning”">

9. 👁 watched, 1 s after type “” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after type “” into “Search files by meaning”">

10. 👁 watched, 1.5 s after type “” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after type “” into “Search files by meaning”">

11. 👁 watched, 2 s after type “” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after type “” into “Search files by meaning”">

12. 👁 watched, 2.5 s after type “” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.5 s after type “” into “Search files by meaning”">

13. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, press Control+a on “Search files by meaning”">

14. after: type “tractor parts” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “tractor parts” into “Search files by meaning”">

15. 👁 watched, 0.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.5 s after press Backspace on “Search files by meaning”">

16. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

17. 👁 watched, 1.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after press Backspace on “Search files by meaning”">

18. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="the hint: the final screen">
