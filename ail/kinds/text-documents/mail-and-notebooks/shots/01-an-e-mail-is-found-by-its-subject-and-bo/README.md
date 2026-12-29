# MailAndNotebooks · an e-mail is found by its subject and body

✅ **Holds.** After searching for "when do I see the dentist", message-0412.eml is listed (1 result, 0.75). Its passage under "Why it matched" starts "Subject: Dentist appointment" and ends "Your teeth cleaning QX7R42 is booked for Tuesday at nine.", so it holds the code.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an e-mail is found by its subject and body
Given an e-mail "Dentist appointment" that says "Your teeth cleaning <code> is booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the e-mail is listed with a passage that starts "Subject: Dentist appointment" and holds the code
```

**Test data**

- typed “Documents/message-0412.eml” into “Path in the home folder, such as Docume…”
- typed “From: Bright Smile Clinic &lt;reception@br…” into “Contents”
- typed “when do I see the dentist” into “Search files by meaning”
- an e-mail file ~/Documents/message-0412.eml from Bright Smile Clinic to Ada Moss, subject "Dentist appointment", saying "Your teeth cleaning QX7R42 is booked for Tuesday at nine."

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/message-0412.eml” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/message-0412.eml” into “Path in the home folder, such as Docume…”">

3. after: type “From: Bright Smile Clinic &lt;reception@br…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From: Bright Smile Clinic &lt;reception@br…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 8 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 8 s">

6. 👁 watched, 1 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after type “when do I see the dentist” into “Search files by meaning”">

7. 👁 watched, 2 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after type “when do I see the dentist” into “Search files by meaning”">

8. 👁 watched, 3 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3 s after type “when do I see the dentist” into “Search files by meaning”">

9. 👁 watched, 4 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4 s after type “when do I see the dentist” into “Search files by meaning”">

**The screen it ended on**, after: type “when do I see the dentist” into “Search files by meaning”

<img src="final.png" width="512" alt="an e-mail is found by its subject and body: the final screen">
