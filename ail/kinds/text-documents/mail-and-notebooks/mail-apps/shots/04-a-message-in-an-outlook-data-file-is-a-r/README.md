# MailApps · a message in an Outlook data file is a result of its own and opens as an e-mail

✅ **Holds.** Searching for "message sent automatically by Outlook while testing" listed a result named "Microsoft Outlook Test Message" in ~/Documents/Outlook Files/archive.pst/Inbox. Pressing Enter on it opened an e-mail file named after the subject: the desktop shows "Opened by the app: …/opened-mail/Microsoft Outlook Test Message (55a4d72e67d1ba3c).eml".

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
- an Outlook data file saved at ~/Documents/Outlook Files/archive.pst, whose Inbox holds the message "Microsoft Outlook Test Message"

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

5. after: wait 8 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 8 s">

6. after: type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “message sent automatically by Outlook w…” into “Search files by meaning”">

7. 👁 watched, 1 s after press Enter on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after press Enter on “Search files by meaning”">

8. 👁 watched, 2 s after press Enter on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2 s after press Enter on “Search files by meaning”">

9. 👁 watched, 3 s after press Enter on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3 s after press Enter on “Search files by meaning”">

10. 👁 watched, 4 s after press Enter on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 4 s after press Enter on “Search files by meaning”">

11. 👁 watched, 5 s after press Enter on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 5 s after press Enter on “Search files by meaning”">

12. 👁 watched, 6 s after press Enter on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 6 s after press Enter on “Search files by meaning”">

**The screen it ended on**, after: press Enter on “Search files by meaning”

<img src="final.png" width="512" alt="a message in an Outlook data file is a result of its own and opens as an e-mail: the final screen">
