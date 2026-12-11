# MailApps · a message in an Outlook data file is a result of its own and opens as an e-mail

✅ **Holds.** Searching for the phrase listed a result named after the message's subject, "Microsoft Outlook Test Message", in archive.pst's Inbox; that is what I clicked "Open" on. After opening, the launcher hid and the desktop tools report "Opened by the app: …/opened-mail/Microsoft Outlook Test Message (55a4d72e67d1ba3c).eml": an e-mail file named after the subject was opened.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a message in an Outlook data file is a result of its own and opens as an e-mail
Given an Outlook data file in the Documents folder whose Inbox holds the message "Microsoft Outlook Test
Message", sent automatically by Outlook while testing the account
When the user searches for "message sent automatically by Outlook while testing"
Then the message is listed by its subject, in the data file's Inbox
When the user opens it
Then an e-mail file named after the subject opens
```

**Test data**

- chose “Save an Outlook data file” in “Tool to run”
- typed “Documents/Outlook Files/archive.pst” into “Path in the home folder, such as Docume…”
- typed “message sent automatically by Outlook w…” into “Search files by meaning”
- an Outlook data file ~/Documents/Outlook Files/archive.pst whose Inbox holds the message "Microsoft Outlook Test Message", saved with the desktop tool "Save an Outlook data file"

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an Outlook data file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an Outlook data file” in “Tool to run”">

3. after: type “Documents/Outlook Files/archive.pst” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/Outlook Files/archive.pst” into “Path in the home folder, such as Docume…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

8. 👁 watched, click “Open”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, click “Open”">

9. 👁 watched, 1 s after click “Open”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after click “Open”">

10. 👁 watched, 2 s after click “Open”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after click “Open”">

11. 👁 watched, 3 s after click “Open”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after click “Open”">

12. 👁 watched, 4 s after click “Open”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 4 s after click “Open”">

**The screen it ended on**, after: type “message sent automatically by Outlook w…” into “Search files by meaning”

<img src="final.png" width="512" alt="a message in an Outlook data file is a result of its own and opens as an e-mail: the final screen">
