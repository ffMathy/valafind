# WatchChanges · a deleted file disappears from the results

✅ **Holds.** Before the deletion, "deleted-k7p2.txt" was listed for "polar bear ice". After deleting it and leaving the search box empty for a minute, the same search shows "No matching files" and "0 results", so "deleted-k7p2.txt" is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted file disappears from the results
Given "Inbox/<id>/deleted-<id>.txt" about a polar bear on the ice is listed when searching for it
When the user deletes it and leaves the search box empty for a minute
Then searching for "polar bear ice" soon no longer lists "deleted-<id>.txt"
```

**Test data**

- typed “Inbox/k7p2/deleted-k7p2.txt” into “Path in the home folder, such as Docume…”
- typed “A polar bear on the ice. The white pola…” into “Contents”
- typed “polar bear ice” into “Search files by meaning”
- chose “Delete a file” in “Tool to run”
- typed “Inbox/k7p2/deleted-k7p2.txt” into “Path in the home folder”
- a text file Inbox/k7p2/deleted-k7p2.txt about a polar bear on the ice, saved in the home folder and then deleted

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7p2/deleted-k7p2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7p2/deleted-k7p2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A polar bear on the ice. The white pola…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A polar bear on the ice. The white pola…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “polar bear ice” into “Search files by meaning”">

6. after: wait 5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 5 s">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. after: press Control+a on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Control+a on “Search files by meaning”">

9. after: press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Backspace on “Search files by meaning”">

10. after: choose “Delete a file” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Delete a file” in “Tool to run”">

11. after: type “Inbox/k7p2/deleted-k7p2.txt” into “Path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Inbox/k7p2/deleted-k7p2.txt” into “Path in the home folder”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

**The screen it ended on**, after: type “polar bear ice” into “Search files by meaning”

<img src="final.png" width="512" alt="a deleted file disappears from the results: the final screen">
