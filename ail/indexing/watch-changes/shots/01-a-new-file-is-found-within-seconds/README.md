# WatchChanges · a new file is found within seconds

✅ **Holds.** With Valafind "Up to date", ~/Inbox/7342/added-7342.txt was saved once. Several seconds later, searching for "harbour sailing boats" shows "1 result" under "Best matches by meaning": "added-7342.txt" in ~/Inbox/7342, with the excerpt "A quiet harbour full of sailing boats."

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a new file is found within seconds
Given Valafind is up to date
When the user saves "Inbox/<id>/added-<id>.txt" in the home folder, about a harbour full of sailing boats
Then, a few seconds later on an idle computer and later on a busy one, searching for "harbour sailing boats" lists "added-<id>.txt"
```

**Test data**

- typed “Inbox/7342/added-7342.txt” into “Path in the home folder, such as Docume…”
- typed “A quiet harbour full of sailing boats. …” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- a text file ~/Inbox/7342/added-7342.txt saying "A quiet harbour full of sailing boats. The sailing boats rock gently at their moorings while the harbour master watches the tide come in."

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/7342/added-7342.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/7342/added-7342.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A quiet harbour full of sailing boats. …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A quiet harbour full of sailing boats. …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 6 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 6 s">

6. after: type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “harbour sailing boats” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a new file is found within seconds: the final screen">
