# MailApps · a message in Thunderbird is found

✅ **Holds.** After searching "when do I see the dentist", the one result is "Inbox" (~/.thunderbird/k3x9p2.default-release/Mail/Local Folders, match 0.74). Its passage reads "Subject: Dentist appointment From: Bright Smile Dental … Your teeth cleaning QZ-7314 is booked for Tuesday at nine.", which holds the code QZ-7314.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a message in Thunderbird is found
Given Thunderbird's Inbox holds a message "Dentist appointment" that says "Your teeth cleaning <code> is
booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the Inbox is listed with a passage that holds the code
```

**Test data**

- typed “.thunderbird/k3x9p2.default-release/Mai…” into “Path in the home folder, such as Docume…”
- typed “From - Tue Dec 08 09:00:00 2026
From: B…” into “Contents”
- typed “when do I see the dentist” into “Search files by meaning”
- a Thunderbird Inbox mail folder at ~/.thunderbird/k3x9p2.default-release/Mail/Local Folders/Inbox holding one message "Dentist appointment" from Bright Smile Dental, body "Your teeth cleaning QZ-7314 is booked for Tuesday at nine."

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/k3x9p2.default-release/Mai…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/k3x9p2.default-release/Mai…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Tue Dec 08 09:00:00 2026
From: B…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Tue Dec 08 09:00:00 2026
From: B…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “when do I see the dentist” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a message in Thunderbird is found: the final screen">
