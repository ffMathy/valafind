# WatchChanges · a new file is found within seconds

✅ **Holds.** Valafind showed "Up to date" before the file was saved. Searching "harbour sailing boats" then showed "1 result": added-k7q3.txt under ~/Inbox/k7q3, Today 12:13, with the harbour text as its excerpt, about 3 s after typing (watched screen 2). This was on an idle computer.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a new file is found within seconds
Given Valafind is up to date
When the user saves "Inbox/<id>/added-<id>.txt" in the home folder, about a harbour full of sailing boats
Then, a few seconds later on an idle computer and later on a busy one, searching for "harbour sailing boats" lists "added-<id>.txt"
```

**Test data**

- typed “Inbox/k7q3/added-k7q3.txt” into “Path in the home folder, such as Docume…”
- typed “A harbour full of sailing boats, their …” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- a text file ~/Inbox/k7q3/added-k7q3.txt about a harbour full of sailing boats, saved with the Desktop tools

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q3/added-k7q3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q3/added-k7q3.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A harbour full of sailing boats, their …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A harbour full of sailing boats, their …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.6 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.6 s after type “harbour sailing boats” into “Search files by meaning”">

6. 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”">

7. 👁 watched, 4.5 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4.5 s after type “harbour sailing boats” into “Search files by meaning”">

8. 👁 watched, 6.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 6.1 s after type “harbour sailing boats” into “Search files by meaning”">

**The screen it ended on**, after: type “harbour sailing boats” into “Search files by meaning”

<img src="final.png" width="512" alt="a new file is found within seconds: the final screen">
