# MailAndNotebooks · every message in a mailbox file is searched

❌ **Does not hold.** ~/Mail/weekend.mbox holds both messages: the first says "We should paint the fence green this weekend." and the second "The chess tournament QX7-ORCHID-42 starts at noon." The index says "Up to date". After running the search for "chess competition" again, the launcher shows "0 results · 581 ms" and "No matching files". The scenario says the mailbox is listed with the second message's passage.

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

- typed “Mail/weekend.mbox” into “Path in the home folder, such as Docume…”
- typed “From alice@example.com Sat Jun  1 09:00…” into “Contents”
- chose “Save a long text file” in “Tool to run”
- chose “Save an encoded or binary file” in “Tool to run”
- chose “Make a document” in “Tool to run”
- typed “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “Mail/weekend.mbox” into “Path in the home folder”
- typed “We should paint the fence green this we…” into “Paragraphs, separated by |”
- typed “chess competition” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Mail/weekend.mbox” into “Path in the home folder, such as .confi…”
- a mailbox ~/Mail/weekend.mbox with two messages: 'Message 1' saying "We should paint the fence green this weekend." and 'Message 2' saying "The chess tournament QX7-ORCHID-42 starts at noon."

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Mail/weekend.mbox” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Mail/weekend.mbox” into “Path in the home folder, such as Docume…”">

2. before: type “From alice@example.com Sat Jun  1 09:00…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “From alice@example.com Sat Jun  1 09:00…” into “Contents”">

3. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-03.png" width="320" alt="step 3: before: choose “Save a long text file” in “Tool to run”">

4. before: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Save an encoded or binary file” in “Tool to run”">

5. before: choose “Make a document” in “Tool to run”<br>
   <img src="step-05.png" width="320" alt="step 5: before: choose “Make a document” in “Tool to run”">

6. before: type “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

7. before: type “Mail/weekend.mbox” into “Path in the home folder”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Mail/weekend.mbox” into “Path in the home folder”">

8. before: type “We should paint the fence green this we…” into “Paragraphs, separated by |”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “We should paint the fence green this we…” into “Paragraphs, separated by |”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: type “chess competition” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “chess competition” into “Search files by meaning”">

11. before: wait 3 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 3 s">

12. before: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-12.png" width="320" alt="step 12: before: choose “Show a file of the home folder” in “Tool to run”">

13. before: type “Mail/weekend.mbox” into “Path in the home folder, such as .confi…”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “Mail/weekend.mbox” into “Path in the home folder, such as .confi…”">

14. before: click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Run tool”">

15. before: click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Run tool”">

16. before: press Enter on “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: press Enter on “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="every message in a mailbox file is searched: the final screen">
