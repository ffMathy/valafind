# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists the Inbox (~/.thunderbird/k7q2.default-release/Mail/Local Folders) with the passage "…The chess tournament ZX4817 starts at noon.", which holds the code (visible in full under "Why it matched"). The details pane's preview starts "Subject: Saturday" and shows the newer chess message before the older "We should paint the fence green this weekend.", although the file holds the fence message first.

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

- chose “Save an encoded or binary file” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “.thunderbird/k7q2.default-release/Mail/…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 21 10:00:00 2026
X-Mozil…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/k7q2.default-release/Mail/…” into “Path in the home folder, such as .confi…”
- typed “chess competition” into “Search files by meaning”
- a Thunderbird Inbox at ~/.thunderbird/k7q2.default-release/Mail/Local Folders/Inbox
- in it, first, an older message "Weekend plans" from Ada Brown, 21 Dec 2026: "We should paint the fence green this weekend."
- after it, a newer message "Saturday" from Carl White, 28 Dec 2026: "The chess tournament ZX4817 starts at noon." (code ZX4817)

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “.thunderbird/k7q2.default-release/Mail/…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “.thunderbird/k7q2.default-release/Mail/…” into “Path in the home folder, such as Docume…”">

5. after: type “From - Mon Dec 21 10:00:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “From - Mon Dec 21 10:00:00 2026
X-Mozil…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “.thunderbird/k7q2.default-release/Mail/…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “.thunderbird/k7q2.default-release/Mail/…” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
