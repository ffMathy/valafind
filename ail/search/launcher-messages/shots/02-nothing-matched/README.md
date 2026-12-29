# LauncherMessages · nothing matched

✅ **Holds.** With the Slides filter chosen and only a text file indexed, searching "lease deposit" shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files." The heading row still reads "0 results · 250 ms" beside "Best matches by meaning".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: nothing matched
Given no indexed file passes the chosen filters
When the user searches
Then the list shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files."
And the heading row still reads "0 results · 1 ms" or so
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The lease where we negotiated the depos…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- a text file ~/Documents/lease.txt reading "The lease where we negotiated the deposit with the landlord.", and no slides, so nothing passes the Slides filter

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease where we negotiated the depos…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease where we negotiated the depos…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. after: click “Slides”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Slides”">

7. 👁 watched, 0.5 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after type “lease deposit” into “Search files by meaning”">

8. 👁 watched, 1 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after type “lease deposit” into “Search files by meaning”">

9. 👁 watched, 1.5 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after type “lease deposit” into “Search files by meaning”">

10. 👁 watched, 2 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after type “lease deposit” into “Search files by meaning”">

11. 👁 watched, 2.5 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.5 s after type “lease deposit” into “Search files by meaning”">

12. 👁 watched, 3 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after type “lease deposit” into “Search files by meaning”">

**The screen it ended on**, after: type “lease deposit” into “Search files by meaning”

<img src="final.png" width="512" alt="nothing matched: the final screen">
