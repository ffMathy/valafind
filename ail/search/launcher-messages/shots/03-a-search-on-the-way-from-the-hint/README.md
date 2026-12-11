# LauncherMessages · a search on the way from the hint

❌ **Does not hold.** After typing "the lease where we negotiated the deposit" with the hint shown, the first search took 2312 ms (heading row now reads "0 results · 2312 ms"). During the ~2 s of watched frames before it answered, the hint's title still read "Search your files by meaning" and never changed. The scenario says the title reads "Searching…" until the results come.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search on the way from the hint
Given the hint is shown
When the user types and the first search has not answered yet
Then the hint's title reads "Searching…" until the results come
```

**Test data**

- typed “the lease where we negotiated the depos…” into “Search files by meaning”

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

2. 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-02.png" width="320" alt="step 2: 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

3. 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-03.png" width="320" alt="step 3: 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

4. 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

5. 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

6. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

7. 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

8. 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. before: wait 2.5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 2.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a search on the way from the hint: the final screen">
