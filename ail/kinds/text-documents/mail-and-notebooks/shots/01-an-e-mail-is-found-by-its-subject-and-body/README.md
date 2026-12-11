# MailAndNotebooks · an e-mail is found by its subject and body

✅ **Holds.** Searching "when do I see the dentist" lists dentist.eml (0.77). Its passage, in the list and under "Why it matched", starts "Subject: Dentist appointment" and goes on with From, To, Date and the body "Your teeth cleaning VX-4821 is booked for Tuesday at nine.", so it holds the code.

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
- ~/Documents/dentist.eml: an e-mail with subject "Dentist appointment" from clinic@smile-dental.example, body "Your teeth cleaning VX-4821 is booked for Tuesday at nine."

**Steps** (5)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”">

2. before: type “Subject: Dentist appointment
From: clin…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Subject: Dentist appointment
From: clin…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “when do I see the dentist” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="an e-mail is found by its subject and body: the final screen">
