# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching "who repairs the kitchen sink" lists 1 result, the Evolution message 1700000000.1234_1.host:2,S in ~/.local/share/evolution/mail/local/cur, with the passage "The plumber PLB74926 comes on Friday to fix the sink." The settings file's code QX58213 is not shown anywhere: not in the list, the details pane or the preview, and the status says "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a message in Evolution is found, and the rest of its folders are not read
Given a message in Evolution's local Inbox that says "The plumber <code> comes on Friday to fix the sink."
And Evolution's settings file next to it, saying "Kitchen sink repair schedule <other code>"
When the user searches for "who repairs the kitchen sink"
Then the message is listed with a passage that holds the code
And the other code is not shown anywhere
```

**Test data**

- typed “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”
- typed “Kitchen sink repair schedule QX58213” into “Contents”
- chose “Save an encoded or binary file” in “Tool to run”
- typed “Subject: Friday visit
From: Sam Reed &lt;s…” into “Text (for random bytes: how many, such …”
- typed “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Logs/r…”
- typed “latin-1” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as .confi…”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- Evolution settings file ~/.local/share/evolution/mail/local/settings.txt saying "Kitchen sink repair schedule QX58213"
- Evolution message ~/.local/share/evolution/mail/local/cur/1700000000.1234_1.host:2,S, subject "Friday visit", from Sam Reed to Ada Holm, saying "The plumber PLB74926 comes on Friday to fix the sink."

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”">

3. after: type “Kitchen sink repair schedule QX58213” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Kitchen sink repair schedule QX58213” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save an encoded or binary file” in “Tool to run”">

6. after: type “Subject: Friday visit
From: Sam Reed &lt;s…” into “Text (for random bytes: how many, such …”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Subject: Friday visit
From: Sam Reed &lt;s…” into “Text (for random bytes: how many, such …”">

7. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Logs/r…”">

8. after: type “latin-1” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “latin-1” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Show a file of the home folder” in “Tool to run”">

11. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as .confi…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. 👁 watched, 1 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1 s after type “who repairs the kitchen sink” into “Search files by meaning”">

14. 👁 watched, 2 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after type “who repairs the kitchen sink” into “Search files by meaning”">

15. 👁 watched, 3 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 3 s after type “who repairs the kitchen sink” into “Search files by meaning”">

16. 👁 watched, 4 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 4 s after type “who repairs the kitchen sink” into “Search files by meaning”">

**The screen it ended on**, after: type “who repairs the kitchen sink” into “Search files by meaning”

<img src="final.png" width="512" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
