# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists one result, "Inbox" (~/.thunderbird/x7k2.default-release/Mail/Local Folders). Its passage starts "Subject: Chess tournament From: Club Secretary ..." and holds "The chess tournament CHX-4417 starts at noon." The newer message comes first, before the older "Weekend plans" message.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Thunderbird's newest message comes first
Given Thunderbird's Inbox holds a message "We should paint the fence green this weekend.", then a newer
message "The chess tournament <code> starts at noon."
When the user searches for "chess competition"
Then the Inbox is listed with a passage that starts "Subject:" and holds the code
```

**Test data**

- typed “.thunderbird/x7k2.default-release/Mail/…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 07 10:00:00 2026
X-Mozil…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- a Thunderbird Inbox mbox at ~/.thunderbird/x7k2.default-release/Mail/Local Folders/Inbox with an older message "Weekend plans" (We should paint the fence green this weekend.) and a newer message "Chess tournament" (The chess tournament CHX-4417 starts at noon.)

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/x7k2.default-release/Mail/…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/x7k2.default-release/Mail/…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Mon Dec 07 10:00:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Mon Dec 07 10:00:00 2026
X-Mozil…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”">

7. 👁 watched, 3 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3 s after type “chess competition” into “Search files by meaning”">

8. 👁 watched, 4.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after type “chess competition” into “Search files by meaning”">

9. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “chess competition” into “Search files by meaning”">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”">

12. 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”">

13. 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
