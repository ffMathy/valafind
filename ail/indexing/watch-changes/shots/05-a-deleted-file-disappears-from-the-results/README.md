# WatchChanges · a deleted file disappears from the results

✅ **Holds.** Before the delete, searching "polar bear ice" listed deleted-k7q2.txt (score 0.73). The tool reported "deleted ~/Inbox/k7q2/deleted-k7q2.txt". After 60 s with the search box empty, searching "polar bear ice" shows "0 results" and "No matching files", so deleted-k7q2.txt is no longer listed.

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
- ~/Inbox/k7q2/deleted-k7q2.txt, a text file about a polar bear walking across the sea ice, saved and then deleted

**Steps** (14)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A polar bear walks slowly across the se…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A polar bear walks slowly across the se…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: wait 5 s<br>
   <img src="step-04.png" width="320" alt="step 4: before: wait 5 s">

5. before: wait 2 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 2 s">

6. before: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “” into “Search files by meaning”">

7. before: press Control+a on “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: press Control+a on “Search files by meaning”">

8. before: press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: press Backspace on “Search files by meaning”">

9. before: press Delete on “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: before: press Delete on “Search files by meaning”">

10. before: choose “Delete a file” in “Tool to run”<br>
   <img src="step-10.png" width="320" alt="step 10: before: choose “Delete a file” in “Tool to run”">

11. before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 60 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 60 s">

14. before: wait 2 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a deleted file disappears from the results: the final screen">
