# LauncherMessages · a search on the way from the hint

✅ **Holds.** Before typing, the list showed the hint titled "Search your files by meaning". After typing the question, the hint's title read "Searching…" from about 1.8 s to 2.6 s, with the hint lines still under it. At 2.8 s the results arrived ("2 results · 348 ms": lease-notes.txt 0.87, garden-plan.txt 0.58) and replaced the hint.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search on the way from the hint
Given a few files are indexed, so a search reads the question with the model and takes a moment
And the hint is shown
When the user types and the first search has not answered yet
Then the hint's title reads "Searching…" until the results come
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the apartment lease: we negoti…” into “Contents”
- typed “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden plan for spring: tomatoes along …” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/lease-notes.txt: notes on the apartment lease where the deposit was negotiated
- ~/Documents/garden-plan.txt: a spring garden plan

**Steps** (22)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on the apartment lease: we negoti…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on the apartment lease: we negoti…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Garden plan for spring: tomatoes along …” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Garden plan for spring: tomatoes along …” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

8. 👁 watched, 0.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 0.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. 👁 watched, 0.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 0.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 0.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 0.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 0.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 0.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, 1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

13. 👁 watched, 1.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

14. 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

15. 👁 watched, 1.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

16. 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

17. 👁 watched, 2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

18. 👁 watched, 2.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 2.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

19. 👁 watched, 2.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 2.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. 👁 watched, 2.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 2.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

22. 👁 watched, 3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a search on the way from the hint: the final screen">
