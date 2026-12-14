# LauncherMessages · a search on the way from the hint

✅ **Holds.** With two files indexed and the hint shown (watched screens 1–6 title "Search your files by meaning"), typing the question turned the hint's title into "Searching…" (watched screens 7–15), and it stayed so until the results came: lease.txt 0.85 and garden.txt 0.59, "2 results · 741 ms".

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

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “Residential lease for the flat on Elm S…” into “Contents”
- typed “Documents/garden.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the vegetable garden: plant to…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/lease.txt: a residential lease where the deposit was negotiated down to one month's rent
- ~/Documents/garden.txt: notes on the vegetable garden

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Residential lease for the flat on Elm S…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Residential lease for the flat on Elm S…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/garden.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Notes on the vegetable garden: plant to…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Notes on the vegetable garden: plant to…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

13. 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

14. 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

15. 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

16. 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

17. 👁 watched, 2.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

18. 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

19. 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. 👁 watched, 2.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

22. 👁 watched, 3.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

**The screen it ended on**, after: type “the lease where we negotiated the depos…” into “Search files by meaning”

<img src="final.png" width="512" alt="a search on the way from the hint: the final screen">
