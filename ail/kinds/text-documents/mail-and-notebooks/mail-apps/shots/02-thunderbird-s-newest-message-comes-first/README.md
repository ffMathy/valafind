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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”">

2. before: type “From - Mon Dec 07 10:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “From - Mon Dec 07 10:00:00 2026
Subject…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “chess competition” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “chess competition” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

6. before: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-06.png" width="320" alt="step 6: before: choose “Show a file of the home folder” in “Tool to run”">

7. before: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: wait 2 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 2 s">

10. before: type “chess competition” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “chess competition” into “Search files by meaning”">

11. 👁 watched, 1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 1 s after type “chess competition” into “Search files by meaning”">

12. 👁 watched, 2 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 2 s after type “chess competition” into “Search files by meaning”">

13. 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”">

14. 👁 watched, click “Main menu”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, click “Main menu”">

15. before: click “Cancel”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Cancel”">

16. before: click “Cancel”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Cancel”">

17. before: wait 2 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 2 s">

18. before: type “chess competition” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “chess competition” into “Search files by meaning”">

19. 👁 watched, 1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 1 s after type “chess competition” into “Search files by meaning”">

20. 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”">

21. 👁 watched, 3 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 3 s after type “chess competition” into “Search files by meaning”">

22. 👁 watched, click “Mail”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, click “Mail”">

**The screen it ended on**

<img src="final.png" width="480" alt="Thunderbird's newest message comes first: the final screen">
