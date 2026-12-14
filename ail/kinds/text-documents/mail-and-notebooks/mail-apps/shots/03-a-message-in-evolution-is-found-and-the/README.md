# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching "who repairs the kitchen sink" lists one result, the Evolution message 1765700000.4417_1.localhost:2,S in ~/.local/share/evolution/mail/local/cur. Its passage reads "Subject: Sink repair visit … The plumber PLM-4417 comes on Friday to fix the sink." The settings file's code KSR-9082 is not in the result list, in Why it matched or in the preview. The status says "Up to date".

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
- typed “From: Hans Berger &lt;hans@plumbing.exampl…” into “Contents”
- typed “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”
- typed “[Settings]
Note=Kitchen sink repair sch…” into “Contents”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- an Evolution message ~/.local/share/evolution/mail/local/cur/1765700000.4417_1.localhost:2,S, "Sink repair visit" from Hans Berger, saying "The plumber PLM-4417 comes on Friday to fix the sink."
- an Evolution settings file ~/.local/share/evolution/mail/local/settings.ini saying "Kitchen sink repair schedule KSR-9082"

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”">

3. after: type “From: Hans Berger &lt;hans@plumbing.exampl…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From: Hans Berger &lt;hans@plumbing.exampl…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”">

6. after: type “[Settings]
Note=Kitchen sink repair sch…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “[Settings]
Note=Kitchen sink repair sch…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “who repairs the kitchen sink” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
