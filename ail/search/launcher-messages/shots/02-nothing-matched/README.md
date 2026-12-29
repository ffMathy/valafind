# LauncherMessages · nothing matched

✅ **Holds.** With the Slides filter on and no slides indexed, searching "lease deposit" shows "No matching files" and "Try describing it differently, pick another filter, or wait for indexing to cover more of your files." The heading row still reads "Best matches by meaning" with "0 results · 581 ms".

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

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “This is the lease where we negotiated t…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- a text file ~/Documents/lease.txt reading "This is the lease where we negotiated the deposit with the landlord.", which the Slides filter leaves out

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

6. after: type “This is the lease where we negotiated t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “This is the lease where we negotiated t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: click “Slides”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Slides”">

9. 👁 watched, 0.5 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after type “lease deposit” into “Search files by meaning”">

10. 👁 watched, 1 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after type “lease deposit” into “Search files by meaning”">

11. 👁 watched, 1.5 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after type “lease deposit” into “Search files by meaning”">

12. 👁 watched, 2.1 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after type “lease deposit” into “Search files by meaning”">

13. 👁 watched, 2.6 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2.6 s after type “lease deposit” into “Search files by meaning”">

14. 👁 watched, 3.1 s after type “lease deposit” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 3.1 s after type “lease deposit” into “Search files by meaning”">

**The screen it ended on**, after: type “lease deposit” into “Search files by meaning”

<img src="final.png" width="512" alt="nothing matched: the final screen">
