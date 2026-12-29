# WatchChanges · a new file is found within seconds

✅ **Holds.** Valafind said "Up to date" before the save. After Inbox/h7k2/added-h7k2.txt was saved once, it was indexed within about 6 seconds, and searching for "harbour sailing boats" lists "added-h7k2.txt" (~/Inbox/h7k2, Today 09:23, match 0.79) as the only result, with the excerpt "The harbour was full of sailing boats this morning".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a new file is found within seconds
Given Valafind is up to date
When the user saves "Inbox/<id>/added-<id>.txt" in the home folder, about a harbour full of sailing boats
Then, a few seconds later on an idle computer and later on a busy one, searching for "harbour sailing boats" lists "added-<id>.txt"
```

**Test data**

- typed “Inbox/h7k2/added-h7k2.txt” into “Path in the home folder, such as Docume…”
- typed “The harbour was full of sailing boats t…” into “Contents”
- typed “harbour sailing boats” into “Search files by meaning”
- the file ~/Inbox/h7k2/added-h7k2.txt, with the text "The harbour was full of sailing boats this morning, their white sails drying in the sun while the crews tied up along the quay."

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/h7k2/added-h7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/h7k2/added-h7k2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The harbour was full of sailing boats t…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The harbour was full of sailing boats t…” into “Contents”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after click “Run tool”">

6. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Run tool”">

7. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4 s after click “Run tool”">

8. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 5 s after click “Run tool”">

9. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6 s after click “Run tool”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “harbour sailing boats” into “Search files by meaning”">

12. 👁 watched, 2.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after type “harbour sailing boats” into “Search files by meaning”">

13. 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after type “harbour sailing boats” into “Search files by meaning”">

14. 👁 watched, 4 s after type “harbour sailing boats” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4 s after type “harbour sailing boats” into “Search files by meaning”">

**The screen it ended on**, after: type “harbour sailing boats” into “Search files by meaning”

<img src="final.png" width="512" alt="a new file is found within seconds: the final screen">
