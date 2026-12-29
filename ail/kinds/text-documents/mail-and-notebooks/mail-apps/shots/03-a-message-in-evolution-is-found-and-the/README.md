# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching "who repairs the kitchen sink" lists exactly 1 result, the Evolution message 1767000001.4242_1.desktop:2,S in ~/.local/share/evolution/mail/local/cur, with the passage "The plumber QX7391 comes on Friday to fix the sink." The settings file's code ZK5820 is not shown anywhere in Valafind (list, passage or preview), and the index says "Up to date".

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

- typed “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”
- typed “From: Sam Carter &lt;sam@example.com&gt;
To: …” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as .confi…”
- chose “Save a text file” in “Tool to run”
- typed “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”
- typed “Kitchen sink repair schedule ZK5820” into “Contents”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- a message in Evolution's local Inbox (~/.local/share/evolution/mail/local/cur/1767000001.4242_1.desktop:2,S), subject "Friday visit", saying "The plumber QX7391 comes on Friday to fix the sink."
- a settings file next to it (~/.local/share/evolution/mail/local/folders-settings.txt) saying "Kitchen sink repair schedule ZK5820"

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”">

3. after: type “From: Sam Carter &lt;sam@example.com&gt;
To: …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From: Sam Carter &lt;sam@example.com&gt;
To: …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Show a file of the home folder” in “Tool to run”">

6. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as .confi…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Save a text file” in “Tool to run”">

9. after: type “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”">

10. after: type “Kitchen sink repair schedule ZK5820” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Kitchen sink repair schedule ZK5820” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “who repairs the kitchen sink” into “Search files by meaning”">

**The screen it ended on**, after: wait 4 s

<img src="final.png" width="512" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
