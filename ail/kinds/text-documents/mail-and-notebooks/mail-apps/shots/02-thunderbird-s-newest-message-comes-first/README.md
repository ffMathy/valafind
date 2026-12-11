# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists one result, "Inbox" (~/.thunderbird/t3st1ng.default-release/Mail/Local Folders), at 0.67. Its passage holds the code: "…Tournament From: Club &lt;club@example.com&gt; … The chess tournament CHX-5873 starts at noon. Subject: Weekend plans …". The Preview of that Inbox text starts "Subject: Tournament From: Club … The chess tournament CHX-5873 starts at noon." and the older fence message comes after it, so the newest message comes first. Caveat: the list's snippet is cut at the front ("…Tournament"), so only the Preview shows the passage starting with "Subject:".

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

- typed “.thunderbird/t3st1ng.default-release/Ma…” into “Path in the home folder, such as Docume…”
- typed “From - Sat Dec 05 09:00:00 2026
Subject…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- Thunderbird Inbox mbox at ~/.thunderbird/t3st1ng.default-release/Mail/Local Folders/Inbox with two messages: 'Weekend plans' (Dec 5, "We should paint the fence green this weekend.") then the newer 'Tournament' (Dec 9, "The chess tournament CHX-5873 starts at noon.")

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/t3st1ng.default-release/Ma…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/t3st1ng.default-release/Ma…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Sat Dec 05 09:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Sat Dec 05 09:00:00 2026
Subject…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “chess competition” into “Search files by meaning”">

**The screen it ended on**, after: wait 4 s

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
