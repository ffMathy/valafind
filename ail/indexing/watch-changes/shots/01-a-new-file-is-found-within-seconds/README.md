# WatchChanges · a new file is found within seconds

✅ **Holds.** About 3 s after saving ~/Inbox/k7q2m/added-k7q2m.txt, with the CPU at 86% while indexing, searching "harbour sailing boats" shows "1 result", listing "added-k7q2m.txt" under ~/Inbox/k7q2m with the harbour excerpt; the status reads "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a new file is found within seconds
Given Valafind is up to date
When the user saves "Inbox/<id>/added-<id>.txt" in the home folder, about a harbour full of sailing boats
Then, a few seconds later on an idle computer and later on a busy one, searching for "harbour sailing boats" lists "added-<id>.txt"
```

**Test data**

- typed “Inbox/k7q2m/added-k7q2m.txt” into “Path in the home folder, such as Docume…”
- typed “A harbour full of sailing boats: white …” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- a text file ~/Inbox/k7q2m/added-k7q2m.txt about a harbour full of sailing boats, saved with the desktop tool

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2m/added-k7q2m.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2m/added-k7q2m.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A harbour full of sailing boats: white …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A harbour full of sailing boats: white …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “harbour sailing boats” into “Search files by meaning”">

6. 👁 watched, 2 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after type “harbour sailing boats” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”">

8. 👁 watched, 4 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4 s after type “harbour sailing boats” into “Search files by meaning”">

9. 👁 watched, 5 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 5 s after type “harbour sailing boats” into “Search files by meaning”">

10. 👁 watched, 6.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6.1 s after type “harbour sailing boats” into “Search files by meaning”">

11. 👁 watched, 7.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 7.1 s after type “harbour sailing boats” into “Search files by meaning”">

12. 👁 watched, 8.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 8.1 s after type “harbour sailing boats” into “Search files by meaning”">

**The screen it ended on**, after: type “harbour sailing boats” into “Search files by meaning”

<img src="final.png" width="512" alt="a new file is found within seconds: the final screen">
