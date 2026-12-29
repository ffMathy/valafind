# MailAndNotebooks · every message in a mailbox file is searched

✅ **Holds.** Searching for "chess competition" lists club-mail.mbox (0.62), and its passage under "Why it matched" holds the second message: "Subject: Saturday plans From: Bob Stone … The chess tournament QX7431 starts at noon." The preview shows both messages one after another.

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

- chose “Save an encoded or binary file” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/club-mail.mbox” into “Path in the home folder, such as Docume…”
- typed “From ann@example.com Mon Mar 02 09:00:0…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/club-mail.mbox” into “Path in the home folder, such as .confi…”
- typed “chess competition” into “Search files by meaning”
- a mailbox ~/Documents/club-mail.mbox with two messages: "Weekend work" from Ann Miller, saying "We should paint the fence green this weekend.", and "Saturday plans" from Bob Stone, saying "The chess tournament QX7431 starts at noon."

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “Documents/club-mail.mbox” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/club-mail.mbox” into “Path in the home folder, such as Docume…”">

5. after: type “From ann@example.com Mon Mar 02 09:00:0…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “From ann@example.com Mon Mar 02 09:00:0…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “Documents/club-mail.mbox” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/club-mail.mbox” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. 👁 watched, 1 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after type “chess competition” into “Search files by meaning”">

11. 👁 watched, 2 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after type “chess competition” into “Search files by meaning”">

12. 👁 watched, 3 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3 s after type “chess competition” into “Search files by meaning”">

13. 👁 watched, 4 s after type “chess competition” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 4 s after type “chess competition” into “Search files by meaning”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="every message in a mailbox file is searched: the final screen">
