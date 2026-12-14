# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists the Inbox (~/.thunderbird/.../Mail/Local Folders, match 0.66). Its passage holds the code: "...the chess tournament CHX-7429 starts at noon." The Inbox's text begins "Subject: Tournament / From: Club ... / Date: 2026-12-14", so the newer chess message comes before the older "Weekend plans" fence message. The 'Why it matched' excerpt is trimmed with a leading "..." before "Tournament", but the passage it comes from starts "Subject:".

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

- typed “.thunderbird/k3p9x2ab.default-release/M…” into “Path in the home folder, such as Docume…”
- typed “From - Sat Dec 12 09:00:00 2026
Subject…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- a Thunderbird Inbox mbox at ~/.thunderbird/k3p9x2ab.default-release/Mail/Local Folders/Inbox: an older message 'Weekend plans' (2026-12-12) saying "We should paint the fence green this weekend.", then a newer 'Tournament' (2026-12-14) saying "The chess tournament CHX-7429 starts at noon."

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/k3p9x2ab.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/k3p9x2ab.default-release/M…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Sat Dec 12 09:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Sat Dec 12 09:00:00 2026
Subject…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
