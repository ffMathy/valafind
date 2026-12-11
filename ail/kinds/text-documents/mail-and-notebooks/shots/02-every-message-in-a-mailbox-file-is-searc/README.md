# MailAndNotebooks · every message in a mailbox file is searched

✅ **Holds.** Searching "chess competition" lists club.mbox (~/Documents, 0.61). Its passage in the list and under "Why it matched" reads "…Subject: Club news From: Bob &lt;bob@example.com&gt; To: Club &lt;club@example.com&gt; Date: 2025-03-04 11:00 +00:00 The chess tournament CHX-4417 starts at noon." That is the second message, so that message was searched.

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
- typed “From alice@example.com Mon Mar  3 10:00…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- a mailbox ~/Documents/club.mbox with two messages: "Weekend chores" from Alice saying "We should paint the fence green this weekend." and "Club news" from Bob saying "The chess tournament CHX-4417 starts at noon."

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/club.mbox” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/club.mbox” into “Path in the home folder, such as Docume…”">

3. after: type “From alice@example.com Mon Mar  3 10:00…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From alice@example.com Mon Mar  3 10:00…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”">

6. 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”">

7. 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”">

8. 👁 watched, wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, wait 8 s">

9. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “chess competition” into “Search files by meaning”">

10. 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.1 s after type “chess competition” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after type “chess competition” into “Search files by meaning”">

12. 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.1 s after type “chess competition” into “Search files by meaning”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="every message in a mailbox file is searched: the final screen">
