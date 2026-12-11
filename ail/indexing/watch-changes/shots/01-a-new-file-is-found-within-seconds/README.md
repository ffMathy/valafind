# WatchChanges · a new file is found within seconds

✅ **Holds.** After saving ~/Inbox/w7k3q/added-w7k3q.txt with text about a harbour full of sailing boats, I searched "harbour sailing boats". At 1.6 s the panel showed the file being read (Phase 2 · Documents, 0 of 1, "Indexing now"). By 3.1 s the list showed "1 result": "added-w7k3q.txt" in ~/Inbox/w7k3q, match 0.81, with the harbour excerpt highlighted. The status bar says "Up to date".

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
- typed “A busy harbour full of sailing boats, t…” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- a text file ~/Inbox/w7k3q/added-w7k3q.txt: "A busy harbour full of sailing boats, their white sails catching the morning wind as they leave the quay."

**Steps** (8)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/w7k3q/added-w7k3q.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/w7k3q/added-w7k3q.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A busy harbour full of sailing boats, t…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A busy harbour full of sailing boats, t…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “harbour sailing boats” into “Search files by meaning”">

5. 👁 watched, 1.6 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.6 s after type “harbour sailing boats” into “Search files by meaning”">

6. 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”">

7. 👁 watched, 4.5 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 4.5 s after type “harbour sailing boats” into “Search files by meaning”">

8. 👁 watched, 6.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 6.1 s after type “harbour sailing boats” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a new file is found within seconds: the final screen">
