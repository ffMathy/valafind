# MailApps · Thunderbird's newest message comes first

✅ **Holds.** Searching "chess competition" lists the Inbox (~/.thunderbird/abcd1234.default-release/Mail/Local Folders) with the passage "…The chess tournament KX7391 starts at noon.…", which holds the code. The preview in the details pane starts "Subject: Message 2" and shows the newer chess message before the older "We should paint the fence green this weekend."

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Thunderbird's newest message comes first
Given Thunderbird's Inbox holds a message "We should paint the fence green this weekend.", then a newer
message "The chess tournament <code> starts at noon."
When the user searches for "chess competition"
Then the Inbox is listed with a passage that holds the code (the list may cut the passage's start, showing "…")
And the preview in the details pane starts "Subject:" and shows the newer message before the older one
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”
- typed “From - Mon Dec 07 09:00:00 2026\nX-Mozi…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”
- chose “Save a long text file” in “Tool to run”
- chose “Copy a sample file” in “Tool to run”
- chose “Save many text files” in “Tool to run”
- chose “Make a document or a zip archive” in “Tool to run”
- typed “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder”
- typed “We should paint the fence green this we…” into “Paragraphs, separated by |”
- typed “chess competition” into “Search files by meaning”
- a Thunderbird Inbox (mbox) at ~/.thunderbird/abcd1234.default-release/Mail/Local Folders/Inbox with two messages: the older "We should paint the fence green this weekend.", then the newer "The chess tournament KX7391 starts at noon."

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save an encoded or binary file” in “Tool to run”">

5. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Save a text file” in “Tool to run”">

6. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”">

7. after: type “From - Mon Dec 07 09:00:00 2026\nX-Mozi…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “From - Mon Dec 07 09:00:00 2026\nX-Mozi…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Show a file of the home folder” in “Tool to run”">

10. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Save a long text file” in “Tool to run”">

13. after: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Copy a sample file” in “Tool to run”">

14. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Save many text files” in “Tool to run”">

15. after: choose “Make a document or a zip archive” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Make a document or a zip archive” in “Tool to run”">

16. after: type “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “mbox” into “Format: docx, xlsx, pptx, odt, epub, rt…”">

17. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder”">

18. after: type “We should paint the fence green this we…” into “Paragraphs, separated by |”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “We should paint the fence green this we…” into “Paragraphs, separated by |”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-20.png" width="512" alt="step 20: after: choose “Show a file of the home folder” in “Tool to run”">

21. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

**The screen it ended on**, after: type “chess competition” into “Search files by meaning”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
