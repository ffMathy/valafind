# MailApps · Thunderbird's newest message comes first

❌ **Does not hold.** Searching "chess competition" shows "0 results" and "No matching files", under All and under the Mail filter. The scenario says the Inbox is listed with a passage starting "Subject:" that holds the code. Setup was confirmed: the Inbox file is on disk with the fence message and then the newer "Chess tournament" message holding CHX-4821, the home folder is indexed, and the status reads "Up to date".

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

- typed “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 07 10:00:00 2026
Subject…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”
- a Thunderbird Inbox at ~/.thunderbird/k3x9q2.default-release/Mail/Local Folders/Inbox with two messages: "Fence painting" (Mon 07 Dec 2026, "We should paint the fence green this weekend.") and then the newer "Chess tournament" (Tue 08 Dec 2026, "The chess tournament CHX-4821 starts at noon.")

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Mon Dec 07 10:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Mon Dec 07 10:00:00 2026
Subject…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “chess competition” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 2 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 2 s">

11. 👁 watched, 1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “chess competition” into “Search files by meaning”">

12. 👁 watched, 2 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after type “chess competition” into “Search files by meaning”">

13. 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”">

14. 👁 watched, click “Main menu”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, click “Main menu”">

15. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “chess competition” into “Search files by meaning”">

16. after: click “Cancel”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Cancel”">

17. after: click “Cancel”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Cancel”">

18. after: wait 2 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 2 s">

19. 👁 watched, 1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after type “chess competition” into “Search files by meaning”">

20. 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”">

21. 👁 watched, 3 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3 s after type “chess competition” into “Search files by meaning”">

22. 👁 watched, click “Mail”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, click “Mail”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
