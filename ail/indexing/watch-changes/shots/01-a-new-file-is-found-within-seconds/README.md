# WatchChanges · a new file is found within seconds

✅ **Holds.** I saved ~/Inbox/w7k3q/added-w7k3q.txt about a harbour of sailing boats, then searched "harbour sailing boats". About 3 s later the results show "1 result · 331 ms" listing "added-w7k3q.txt" (~/Inbox/w7k3q · Today 06:47, match 0.80), and the status reads "Up to date". The busy-computer case was not set up separately, and the index's state before the save was not checked.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a new file is found within seconds
Given Valafind is up to date
When the user saves "Inbox/<id>/added-<id>.txt" in the home folder, about a harbour full of sailing boats
Then, a few seconds later on an idle computer and later on a busy one, searching for "harbour sailing boats" lists "added-<id>.txt"
```

**Test data**

- typed “Inbox/w7k3q/added-w7k3q.txt” into “Path in the home folder, such as Docume…”
- typed “A harbour full of sailing boats, their …” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- a text file ~/Inbox/w7k3q/added-w7k3q.txt: "A harbour full of sailing boats, their white sails and masts swaying at the moorings while gulls circle over the quay."

**Steps** (10)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/w7k3q/added-w7k3q.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/w7k3q/added-w7k3q.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A harbour full of sailing boats, their …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A harbour full of sailing boats, their …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “harbour sailing boats” into “Search files by meaning”">

5. 👁 watched, 1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “harbour sailing boats” into “Search files by meaning”">

6. 👁 watched, 2 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after type “harbour sailing boats” into “Search files by meaning”">

7. 👁 watched, 3 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after type “harbour sailing boats” into “Search files by meaning”">

8. 👁 watched, 4 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 4 s after type “harbour sailing boats” into “Search files by meaning”">

9. 👁 watched, 5 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 5 s after type “harbour sailing boats” into “Search files by meaning”">

10. 👁 watched, 6 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 6 s after type “harbour sailing boats” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a new file is found within seconds: the final screen">
