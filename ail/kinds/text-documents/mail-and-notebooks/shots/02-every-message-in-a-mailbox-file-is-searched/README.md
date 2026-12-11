# MailAndNotebooks · every message in a mailbox file is searched

✅ **Holds.** Searching "chess competition" lists club.mbox (1 result, match 0.61). Its passage in the list and in "Why it matched" holds the second message: "Subject: Club news From: bob@example.com … The chess tournament ZK-7342 starts at noon."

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

- typed “Mail/club.mbox” into “Path in the home folder, such as Docume…”
- typed “From alice@example.com Mon Dec  7 10:00…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- a mailbox ~/Mail/club.mbox with two messages: "Weekend plans" from alice@example.com saying "We should paint the fence green this weekend." and "Club news" from bob@example.com saying "The chess tournament ZK-7342 starts at noon."

**Steps** (5)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Mail/club.mbox” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Mail/club.mbox” into “Path in the home folder, such as Docume…”">

2. before: type “From alice@example.com Mon Dec  7 10:00…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “From alice@example.com Mon Dec  7 10:00…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “chess competition” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “chess competition” into “Search files by meaning”">

5. before: wait 4 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 4 s">

**The screen it ended on**

<img src="final.png" width="480" alt="every message in a mailbox file is searched: the final screen">
