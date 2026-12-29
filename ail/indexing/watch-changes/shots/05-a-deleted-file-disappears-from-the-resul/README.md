# WatchChanges · a deleted file disappears from the results

✅ **Holds.** Before the deletion, searching for "polar bear ice" listed deleted-k7q2.txt. After deleting it and leaving the search box empty for a minute, the same search shows "No matching files" and "0 results", with the status "Up to date", so deleted-k7q2.txt is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted file disappears from the results
Given "Inbox/<id>/deleted-<id>.txt" about a polar bear on the ice is listed when searching for it
When the user deletes it and leaves the search box empty for a minute
Then searching for "polar bear ice" soon no longer lists "deleted-<id>.txt"
```

**Test data**

- typed “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “A polar bear walks slowly across the se…” into “Contents”
- typed “polar bear ice” into “Search files by meaning”
- chose “Delete a file” in “Tool to run”
- typed “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”
- a text file ~/Inbox/k7q2/deleted-k7q2.txt about a polar bear walking on the ice, saved and later deleted with the desktop tools

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A polar bear walks slowly across the se…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A polar bear walks slowly across the se…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “polar bear ice” into “Search files by meaning”">

6. after: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “” into “Search files by meaning”">

7. after: choose “Delete a file” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Delete a file” in “Tool to run”">

8. after: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: click “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Search files by meaning”">

11. after: press Control+a on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Control+a on “Search files by meaning”">

12. after: press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Backspace on “Search files by meaning”">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

**The screen it ended on**, after: type “polar bear ice” into “Search files by meaning”

<img src="final.png" width="512" alt="a deleted file disappears from the results: the final screen">
