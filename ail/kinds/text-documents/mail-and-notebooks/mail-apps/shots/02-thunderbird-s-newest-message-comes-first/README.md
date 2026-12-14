# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists one result, "Inbox" (~/.thunderbird/x1y2z3.default-release/Mail/Local Folders). Its Preview reads "Subject: Tournament news From: Club &lt;club@example.com&gt; To: me@example.com Date: 2026-12-13 10:00 +00:00 The chess tournament K7Q2 starts at noon. Subject: Weekend plans …". So the passage starts "Subject:", holds the code K7Q2, and puts the newer message before the older fence message. The "Why it matched" snippet shows the same passage, trimmed at its start ("…Tournament news …").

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

- typed “.thunderbird/x1y2z3.default-release/Mai…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 07 09:00:00 2026
From: A…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/x1y2z3.default-release/Mai…” into “Path in the home folder, such as .confi…”
- typed “chess competition” into “Search files by meaning”
- a Thunderbird Inbox mbox at ~/.thunderbird/x1y2z3.default-release/Mail/Local Folders/Inbox with two messages: "Weekend plans" (Ann, 2026-12-07: "We should paint the fence green this weekend.") and the newer "Tournament news" (Club, 2026-12-13: "The chess tournament K7Q2 starts at noon.")

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/x1y2z3.default-release/Mai…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/x1y2z3.default-release/Mai…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Mon Dec 07 09:00:00 2026
From: A…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Mon Dec 07 09:00:00 2026
From: A…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Show a file of the home folder” in “Tool to run”">

6. after: type “.thunderbird/x1y2z3.default-release/Mai…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “.thunderbird/x1y2z3.default-release/Mai…” into “Path in the home folder, such as .confi…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
