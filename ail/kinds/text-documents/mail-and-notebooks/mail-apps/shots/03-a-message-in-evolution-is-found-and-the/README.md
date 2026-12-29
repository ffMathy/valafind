# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching for "who repairs the kitchen sink" lists exactly one result, the message in ~/.local/share/evolution/mail/local/cur, with the passage "The plumber PLM4821 comes on Friday to fix the sink." The app says "Up to date", and the settings file's code KSR7390 is not shown anywhere in Valafind's window (it is only in the desktop tools' own Contents field, outside the app).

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

- chose “Save an encoded or binary file” in “Tool to run”
- typed “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Logs/r…”
- chose “Save a text file” in “Tool to run”
- typed “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”
- typed “From: Sam Porter &lt;sam@example.com&gt;
To: …” into “Contents”
- typed “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”
- typed “Kitchen sink repair schedule KSR7390” into “Contents”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- an Evolution message at ~/.local/share/evolution/mail/local/cur/1767000000.4821_1.desktop:2,S, subject "Friday visit", saying "The plumber PLM4821 comes on Friday to fix the sink."
- a settings file next to it at ~/.local/share/evolution/mail/local/folder-settings.txt, saying "Kitchen sink repair schedule KSR7390"

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Logs/r…”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”">

6. after: type “From: Sam Porter &lt;sam@example.com&gt;
To: …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “From: Sam Porter &lt;sam@example.com&gt;
To: …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”">

9. after: type “Kitchen sink repair schedule KSR7390” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Kitchen sink repair schedule KSR7390” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 1 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “who repairs the kitchen sink” into “Search files by meaning”">

12. 👁 watched, 2 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after type “who repairs the kitchen sink” into “Search files by meaning”">

13. 👁 watched, 3 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after type “who repairs the kitchen sink” into “Search files by meaning”">

14. 👁 watched, 4 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4 s after type “who repairs the kitchen sink” into “Search files by meaning”">

15. 👁 watched, 5 s after type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 5 s after type “who repairs the kitchen sink” into “Search files by meaning”">

**The screen it ended on**, after: type “who repairs the kitchen sink” into “Search files by meaning”

<img src="final.png" width="512" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
