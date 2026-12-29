# MailAndNotebooks · an e-mail is found by its subject and body

✅ **Holds.** Searching "when do I see the dentist" lists dentist.eml (1 result, 0.78). Its passage starts "Subject: Dentist appointment", and "Why it matched" shows it in full, ending "Your teeth cleaning QX7315 is booked for Tuesday at nine.", so it holds the code.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an e-mail is found by its subject and body
Given an e-mail "Dentist appointment" that says "Your teeth cleaning <code> is booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the e-mail is listed with a passage that starts "Subject: Dentist appointment" and holds the code
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/dentist.eml” into “Path in the home folder, such as Docume…”
- typed “Subject: Dentist appointment\nFrom: Bri…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/dentist.eml” into “Path in the home folder, such as .confi…”
- typed “Subject: Dentist appointment
From: Brig…” into “Contents”
- typed “when do I see the dentist” into “Search files by meaning”
- an e-mail file Documents/dentist.eml with the subject "Dentist appointment", from Bright Smile Clinic &lt;clinic@example.com&gt; to Ada &lt;ada@example.com&gt;, dated 2 Nov 2026 10:00, saying "Your teeth cleaning QX7315 is booked for Tuesday at nine." (code QX7315)

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”">

5. after: type “Subject: Dentist appointment\nFrom: Bri…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Subject: Dentist appointment\nFrom: Bri…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “Documents/dentist.eml” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/dentist.eml” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Save an encoded or binary file” in “Tool to run”">

11. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Save a text file” in “Tool to run”">

12. after: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Documents/dentist.eml” into “Path in the home folder, such as Docume…”">

13. after: type “Subject: Dentist appointment
From: Brig…” into “Contents”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Subject: Dentist appointment
From: Brig…” into “Contents”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 2 s">

16. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Show a file of the home folder” in “Tool to run”">

17. after: type “Documents/dentist.eml” into “Path in the home folder, such as .confi…”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “Documents/dentist.eml” into “Path in the home folder, such as .confi…”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “when do I see the dentist” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="an e-mail is found by its subject and body: the final screen">
