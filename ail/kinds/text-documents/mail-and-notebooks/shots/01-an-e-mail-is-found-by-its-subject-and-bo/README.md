# MailAndNotebooks · an e-mail is found by its subject and body

✅ **Holds.** Searching "when do I see the dentist" lists dentist.eml (match 0.77). Its passage in the list and under "Why it matched" reads "Subject: Dentist appointment From: clinic@example.com To: me@example.com Date: 2026-12-07 10:00 +00:00 Your teeth cleaning QZ-7741 is booked for Tuesday at nine." So it starts with the subject and holds the code QZ-7741.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an e-mail is found by its subject and body
Given an e-mail "Dentist appointment" that says "Your teeth cleaning <code> is booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the e-mail is listed with a passage that starts "Subject: Dentist appointment" and holds the code
```

**Test data**

- typed “Documents/dentist.eml” into “Path in the home folder, such as Docume…”
- typed “Subject: Dentist appointment
From: clin…” into “Contents”
- typed “when do I see the dentist” into “Search files by meaning”
- ~/Documents/dentist.eml: a plain-text e-mail "Dentist appointment" from clinic@example.com whose body says "Your teeth cleaning QZ-7741 is booked for Tuesday at nine."

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”">

3. after: type “Subject: Dentist appointment
From: clin…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Subject: Dentist appointment
From: clin…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “when do I see the dentist” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="an e-mail is found by its subject and body: the final screen">
