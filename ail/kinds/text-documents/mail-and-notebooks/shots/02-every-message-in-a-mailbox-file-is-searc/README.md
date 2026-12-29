# MailAndNotebooks · every message in a mailbox file is searched

✅ **Holds.** Searching for "chess competition" lists club-mail.mbox (1 result, 0.62), and its passage in the list and under "Why it matched" holds the second message: "Subject: Message 2 From: Alice Example … The chess tournament QX7314 starts at noon."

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
- chose “Make a document or a zip archive” in “Tool to run”
- typed “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Documents/club-mail.mbox” into “Path in the home folder”
- typed “We should paint the fence green this we…” into “Paragraphs, separated by |”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/club-mail.mbox” into “Path in the home folder, such as .confi…”
- typed “chess competition” into “Search files by meaning”
- a mailbox ~/Documents/club-mail.mbox with two messages: the first says "We should paint the fence green this weekend.", the second says "The chess tournament QX7314 starts at noon."

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Make a document or a zip archive” in “Tool to run”">

5. after: type “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

6. after: type “Documents/club-mail.mbox” into “Path in the home folder”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/club-mail.mbox” into “Path in the home folder”">

7. after: type “We should paint the fence green this we…” into “Paragraphs, separated by |”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “We should paint the fence green this we…” into “Paragraphs, separated by |”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Show a file of the home folder” in “Tool to run”">

10. after: type “Documents/club-mail.mbox” into “Path in the home folder, such as .confi…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Documents/club-mail.mbox” into “Path in the home folder, such as .confi…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “chess competition” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="every message in a mailbox file is searched: the final screen">
