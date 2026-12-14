# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching "who repairs the kitchen sink" lists 1 result: the Evolution message 1765700000.M1P1.host:2,S in ~/.local/share/evolution/mail/local/cur. Its passage reads "Subject: Sink repair visit … The plumber QX7342 comes on Friday to fix the sink.", which holds the code. The settings file next to it (settings.ini, "Kitchen sink repair schedule ZB5918") is not listed, and ZB5918 appears nowhere in the launcher: not in the list, the passage or the preview.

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
- typed “From: Joe Plumber &lt;joe@plumbing.example…” into “Contents”
- typed “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”
- typed “[Settings]
Kitchen sink repair schedule…” into “Contents”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- an Evolution message ~/.local/share/evolution/mail/local/cur/1765700000.M1P1.host:2,S, "Sink repair visit" from Joe Plumber, saying "The plumber QX7342 comes on Friday to fix the sink."
- a settings file ~/.local/share/evolution/mail/local/settings.ini saying "Kitchen sink repair schedule ZB5918"

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”">

3. after: type “From: Joe Plumber &lt;joe@plumbing.example…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From: Joe Plumber &lt;joe@plumbing.example…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”">

6. after: type “[Settings]
Kitchen sink repair schedule…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “[Settings]
Kitchen sink repair schedule…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “who repairs the kitchen sink” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
