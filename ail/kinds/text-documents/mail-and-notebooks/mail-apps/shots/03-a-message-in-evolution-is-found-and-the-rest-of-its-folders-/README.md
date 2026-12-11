# MailApps · a message in Evolution is found, and the rest of its folders are not read

✅ **Holds.** Searching "who repairs the kitchen sink" lists 1 result: the Evolution message ~/.local/share/evolution/mail/local/cur/1765400000.M1P1.desktop:2,S. Its passage reads "Subject: Sink repair visit … The plumber K7Q4PLM comes on Friday to fix the sink." The settings.ini next to it, which holds Z9W2XRT, is not listed. Z9W2XRT appears nowhere in Valafind's list, Why it matched or Preview. The index shows "Up to date".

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
- typed “From: Joe Plumbing &lt;joe@plumbers.exampl…” into “Contents”
- typed “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”
- typed “[Settings]
Note=Kitchen sink repair sch…” into “Contents”
- typed “who repairs the kitchen sink” into “Search files by meaning”
- an Evolution local Inbox message ~/.local/share/evolution/mail/local/cur/1765400000.M1P1.desktop:2,S, "Sink repair visit" from Joe Plumbing, saying "The plumber K7Q4PLM comes on Friday to fix the sink."
- an Evolution settings file ~/.local/share/evolution/mail/local/settings.ini saying "Kitchen sink repair schedule Z9W2XRT"

**Steps** (9)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “.local/share/evolution/mail/local/cur/1…” into “Path in the home folder, such as Docume…”">

2. before: type “From: Joe Plumbing &lt;joe@plumbers.exampl…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “From: Joe Plumbing &lt;joe@plumbers.exampl…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “.local/share/evolution/mail/local/setti…” into “Path in the home folder, such as Docume…”">

5. before: type “[Settings]
Note=Kitchen sink repair sch…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “[Settings]
Note=Kitchen sink repair sch…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: type “who repairs the kitchen sink” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “who repairs the kitchen sink” into “Search files by meaning”">

9. before: wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a message in Evolution is found, and the rest of its folders are not read: the final screen">
