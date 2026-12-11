# MailApps · a message in an Outlook data file is a result of its own and opens as an e-mail

✅ **Holds.** Searching "message sent automatically by Outlook while testing" listed a result named "Microsoft Outlook Test Message" in the data file archive.pst's Inbox. Opening it hid the launcher, and the system opened "/home/user/valafind/.ail/desktop/3/state/data/opened-mail/Microsoft Outlook Test Message (ef469ff736f8356f).eml", an e-mail file named after the subject.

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
- typed “Documents/archive.pst” into “Path in the home folder, such as Docume…”
- typed “message sent automatically by Outlook w…” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- an Outlook data file Documents/archive.pst, saved with the desktop tool, whose Inbox holds "Microsoft Outlook Test Message"

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an Outlook data file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an Outlook data file” in “Tool to run”">

3. after: type “Documents/archive.pst” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/archive.pst” into “Path in the home folder, such as Docume…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

6. 👁 watched, 2.2 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.2 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

8. 👁 watched, wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, wait 5 s">

9. after: type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “message sent automatically by Outlook w…” into “Search files by meaning”">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. after: wait 10 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 10 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: wait 30 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 30 s">

14. after: wait 30 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 30 s">

15. 👁 watched, 1.6 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.6 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

16. 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

17. 👁 watched, 4.6 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 4.6 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

18. 👁 watched, wait 30 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, wait 30 s">

19. after: type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “message sent automatically by Outlook w…” into “Search files by meaning”">

20. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: wait 10 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 10 s">

23. after: wait 5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 5 s">

24. 👁 watched, 1.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

25. 👁 watched, 2.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

26. 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3.1 s after type “message sent automatically by Outlook w…” into “Search files by meaning”">

27. 👁 watched, wait 5 s<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, wait 5 s">

28. after: type “message sent automatically by Outlook w…” into “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: after: type “message sent automatically by Outlook w…” into “Search files by meaning”">

29. 👁 watched, 1.1 s after click “Open”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after click “Open”">

30. 👁 watched, 2.1 s after click “Open”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2.1 s after click “Open”">

31. 👁 watched, 3.1 s after click “Open”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3.1 s after click “Open”">

32. 👁 watched, 4.1 s after click “Open”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4.1 s after click “Open”">

**The screen it ended on**, after: click “Open”

<img src="final.png" width="512" alt="a message in an Outlook data file is a result of its own and opens as an e-mail: the final screen">
