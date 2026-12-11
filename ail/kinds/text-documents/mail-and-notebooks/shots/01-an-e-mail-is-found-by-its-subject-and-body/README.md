# MailAndNotebooks · an e-mail is found by its subject and body

✅ **Holds.** Searching "when do I see the dentist" lists dentist.eml (0.77). Its passage in the list and under "Why it matched" starts "Subject: Dentist appointment" and holds the code DENT-4821 ("Your teeth cleaning DENT-4821 is booked for Tuesday at nine.").

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an e-mail is found by its subject and body
Given an e-mail "Dentist appointment" that says "Your teeth cleaning <code> is booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the e-mail is listed with a passage that starts "Subject: Dentist appointment" and holds the code
```

**Test data**

- chose “Make a document” in “Tool to run”
- typed “eml” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/dentist.eml” into “Path in the home folder”
- typed “Dentist appointment|Your teeth cleaning…” into “Paragraphs, separated by |”
- typed “when do I see the dentist” into “Search files by meaning”
- an e-mail ~/Documents/dentist.eml with subject "Dentist appointment" and body "Your teeth cleaning DENT-4821 is booked for Tuesday at nine."

**Steps** (7)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Make a document” in “Tool to run”">

2. before: type “eml” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “eml” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

3. before: type “Documents/dentist.eml” into “Path in the home folder”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Documents/dentist.eml” into “Path in the home folder”">

4. before: type “Dentist appointment|Your teeth cleaning…” into “Paragraphs, separated by |”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Dentist appointment|Your teeth cleaning…” into “Paragraphs, separated by |”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “when do I see the dentist” into “Search files by meaning”">

7. before: wait 5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="an e-mail is found by its subject and body: the final screen">
