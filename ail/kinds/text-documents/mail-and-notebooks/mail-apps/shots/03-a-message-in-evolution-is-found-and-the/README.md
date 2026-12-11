# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching "who repairs the kitchen sink" lists 1 result: the Evolution message ~/.local/share/evolution/mail/local/cur/1765400000.M1P1.desktop:2,S. Its passage reads "Subject: Sink repair visit … The plumber PLM-4821 comes on Friday to fix the sink." The settings file folders-settings.ini next to it, saying "Kitchen sink repair schedule KSR-9937", is not listed. KSR-9937 appears nowhere in the list, the details or the preview, and the index status says "Up to date".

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
- typed “Subject: Sink repair visit
From: Bob Pl…” into “Contents”
- typed “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”
- typed “[Folder Settings]
Description=Kitchen s…” into “Contents”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- an Evolution message ~/.local/share/evolution/mail/local/cur/1765400000.M1P1.desktop:2,S, "Sink repair visit" from Bob Plumbing, saying "The plumber PLM-4821 comes on Friday to fix the sink."
- an Evolution settings file ~/.local/share/evolution/mail/local/folders-settings.ini saying "Kitchen sink repair schedule KSR-9937"

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”">

3. after: type “Subject: Sink repair visit
From: Bob Pl…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Subject: Sink repair visit
From: Bob Pl…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “.local/share/evolution/mail/local/folde…” into “Path in the home folder, such as Docume…”">

6. after: type “[Folder Settings]
Description=Kitchen s…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “[Folder Settings]
Description=Kitchen s…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
