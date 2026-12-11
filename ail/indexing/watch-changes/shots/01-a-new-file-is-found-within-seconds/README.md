# WatchChanges · a new file is found within seconds

✅ **Holds.** About 4 seconds after saving ~/Inbox/7k3q/added-7k3q.txt, searching "harbour sailing boats" shows "1 result" under "Best matches by meaning": added-7k3q.txt in ~/Inbox/7k3q, Today 13:51, match 0.79, with the harbour excerpt. The status bar says "Up to date". I checked the idle-computer case; the busy-computer case only says the file is found later.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a new file is found within seconds
Given Valafind is up to date
When the user saves "Inbox/<id>/added-<id>.txt" in the home folder, about a harbour full of sailing boats
Then, a few seconds later on an idle computer and later on a busy one, searching for "harbour sailing boats" lists "added-<id>.txt"
```

**Test data**

- typed “Inbox/7k3q/added-7k3q.txt” into “Path in the home folder, such as Docume…”
- typed “A quiet harbour full of sailing boats, …” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- ~/Inbox/7k3q/added-7k3q.txt with text about a quiet harbour full of sailing boats

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/7k3q/added-7k3q.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/7k3q/added-7k3q.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A quiet harbour full of sailing boats, …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A quiet harbour full of sailing boats, …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 4 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 4 s">

**The screen it ended on**, after: type “harbour sailing boats” into “Search files by meaning”

<img src="final.png" width="512" alt="a new file is found within seconds: the final screen">
