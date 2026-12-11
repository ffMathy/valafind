# WatchChanges · a file emptied by the user disappears from the results

❌ **Does not hold.** After emptying emptied-k7q2.txt at step 7 (Save a text file with empty Contents), I searched "jazz trumpet solo" again, waited, and searched once more while watching 10 s. The app still lists "emptied-k7q2.txt" (~/Inbox/k7q2, score 0.79), and the preview still shows "TXT · 111 B" and the old excerpt "A jazz trumpet solo soared over the band…". The status bar says "Up to date". The spec says searching for "jazz trumpet solo" should no longer list "emptied-k7q2.txt".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file emptied by the user disappears from the results
Given "Inbox/<id>/emptied-<id>.txt" about a jazz trumpet solo is listed when searching for it
When the user empties the file, keeping it
Then searching for "jazz trumpet solo" no longer lists "emptied-<id>.txt"
```

**Test data**

- typed “Inbox/k7q2/emptied-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “A jazz trumpet solo soared over the ban…” into “Contents”
- typed “jazz trumpet solo” into “Search files by meaning”
- chose “List the home folder” in “Tool to run”
- ~/Inbox/k7q2/emptied-k7q2.txt saved with "A jazz trumpet solo soared over the band: the trumpeter improvised a long, bright solo in the smoky jazz club.", then saved again with empty contents

**Steps** (22)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/k7q2/emptied-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/k7q2/emptied-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A jazz trumpet solo soared over the ban…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A jazz trumpet solo soared over the ban…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “jazz trumpet solo” into “Search files by meaning”">

5. before: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “jazz trumpet solo” into “Search files by meaning”">

6. 👁 watched, 1.1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.1 s after type “jazz trumpet solo” into “Search files by meaning”">

7. 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”">

8. 👁 watched, type “” into “Contents”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, type “” into “Contents”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “jazz trumpet solo” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 2.1 s after type “jazz trumpet solo” into “Search files by meaning”">

12. 👁 watched, 4.1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 4.1 s after type “jazz trumpet solo” into “Search files by meaning”">

13. 👁 watched, 6 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 6 s after type “jazz trumpet solo” into “Search files by meaning”">

14. 👁 watched, 8 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 8 s after type “jazz trumpet solo” into “Search files by meaning”">

15. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-15.png" width="320" alt="step 15: before: choose “List the home folder” in “Tool to run”">

16. before: click “Run tool”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Run tool”">

17. before: wait 3 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 3 s">

18. before: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “jazz trumpet solo” into “Search files by meaning”">

19. 👁 watched, 2.5 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 2.5 s after type “jazz trumpet solo” into “Search files by meaning”">

20. 👁 watched, 5 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 5 s after type “jazz trumpet solo” into “Search files by meaning”">

21. 👁 watched, 7.5 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 7.5 s after type “jazz trumpet solo” into “Search files by meaning”">

22. 👁 watched, 10 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 10 s after type “jazz trumpet solo” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a file emptied by the user disappears from the results: the final screen">
