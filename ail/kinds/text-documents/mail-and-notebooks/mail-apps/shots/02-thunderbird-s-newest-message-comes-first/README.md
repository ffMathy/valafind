# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists Thunderbird's Inbox (0.66) with the passage "…The chess tournament QZ4817 starts at noon.", which holds the code. The preview in the details pane starts "Subject: Saturday" and shows the newer chess message (2026-12-08) before the older "We should paint the fence green this weekend." (2026-12-07), though the file holds the fence message first.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Thunderbird's newest message comes first
Given Thunderbird's Inbox holds a message "We should paint the fence green this weekend.", then a newer
message "The chess tournament <code> starts at noon."
When the user searches for "chess competition"
Then the Inbox is listed with a passage that holds the code (the list may cut the passage's start, showing "…")
And the preview in the details pane starts "Subject:" and shows the newer message before the older one
```

**Test data**

- typed “.thunderbird/k7x2.default-release/Mail/…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 07 09:00:00 2026
X-Mozil…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/k7x2.default-release/Mail/…” into “Path in the home folder, such as .confi…”
- typed “chess competition” into “Search files by meaning”
- Thunderbird Inbox file ~/.thunderbird/k7x2.default-release/Mail/Local Folders/Inbox (mbox) with two messages, in this order
- older message "Weekend plans" from Bob Hill, 2026-12-07: "We should paint the fence green this weekend."
- newer message "Saturday" from Carol Reed, 2026-12-08: "The chess tournament QZ4817 starts at noon." (code QZ4817)

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/k7x2.default-release/Mail/…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/k7x2.default-release/Mail/…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Mon Dec 07 09:00:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Mon Dec 07 09:00:00 2026
X-Mozil…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Show a file of the home folder” in “Tool to run”">

6. after: type “.thunderbird/k7x2.default-release/Mail/…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “.thunderbird/k7x2.default-release/Mail/…” into “Path in the home folder, such as .confi…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. 👁 watched, 1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after type “chess competition” into “Search files by meaning”">

9. 👁 watched, 2 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after type “chess competition” into “Search files by meaning”">

10. 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”">

11. 👁 watched, 4 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 4 s after type “chess competition” into “Search files by meaning”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
