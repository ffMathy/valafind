# MailAndNotebooks · every message in a mailbox file is searched

✅ **Holds.** Searching "chess competition" lists club.mbox (0.60). Its passage in the list and under "Why it matched" holds the second message: "Subject: Club news From: bob@example.com … The chess tournament KX7-PLM starts at noon.", with "chess" highlighted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: every message in a mailbox file is searched
Given a mailbox whose first message says "We should paint the fence green this weekend." and whose second
says "The chess tournament <code> starts at noon."
When the user searches for "chess competition"
Then the mailbox is listed with the second message's passage
```

**Test data**

- typed “Documents/club.mbox” into “Path in the home folder, such as Docume…”
- typed “From alice@example.com Sat Mar  1 10:00…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/club.mbox” into “Path in the home folder, such as .confi…”
- typed “chess competition” into “Search files by meaning”
- ~/Documents/club.mbox, a mailbox with two messages: "Weekend plans" from alice@example.com saying "We should paint the fence green this weekend." and "Club news" from bob@example.com saying "The chess tournament KX7-PLM starts at noon."

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/club.mbox” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/club.mbox” into “Path in the home folder, such as Docume…”">

3. after: type “From alice@example.com Sat Mar  1 10:00…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From alice@example.com Sat Mar  1 10:00…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Show a file of the home folder” in “Tool to run”">

6. after: type “Documents/club.mbox” into “Path in the home folder, such as .confi…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/club.mbox” into “Path in the home folder, such as .confi…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="every message in a mailbox file is searched: the final screen">
