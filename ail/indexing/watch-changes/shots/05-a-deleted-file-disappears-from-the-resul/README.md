# WatchChanges · a deleted file disappears from the results

✅ **Holds.** Before the deletion, searching "polar bear ice" listed deleted-p7k3q.txt (score 0.73). After deleting it and leaving the search box empty for 60 s, the same search shows "No matching files" and "0 results". deleted-p7k3q.txt is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted file disappears from the results
Given "Inbox/<id>/deleted-<id>.txt" about a polar bear on the ice is listed when searching for it
When the user deletes it and leaves the search box empty for a minute
Then searching for "polar bear ice" soon no longer lists "deleted-<id>.txt"
```

**Test data**

- typed “Inbox/p7k3q/deleted-p7k3q.txt” into “Path in the home folder, such as Docume…”
- typed “A polar bear walks slowly across the se…” into “Contents”
- typed “polar bear ice” into “Search files by meaning”
- chose “Delete a file” in “Tool to run”
- typed “Inbox/p7k3q/deleted-p7k3q.txt” into “Path in the home folder”
- a text file ~/Inbox/p7k3q/deleted-p7k3q.txt about a polar bear walking across the sea ice, saved with the Desktop tools and later deleted with them

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/p7k3q/deleted-p7k3q.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/p7k3q/deleted-p7k3q.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A polar bear walks slowly across the se…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A polar bear walks slowly across the se…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “polar bear ice” into “Search files by meaning”">

6. after: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “” into “Search files by meaning”">

7. after: press Backspace on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Backspace on “Search files by meaning”">

8. after: press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Backspace on “Search files by meaning”">

9. after: press Delete on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Delete on “Search files by meaning”">

10. after: click “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Search files by meaning”">

11. after: press Control+a on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Control+a on “Search files by meaning”">

12. after: press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Backspace on “Search files by meaning”">

13. after: choose “Delete a file” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Delete a file” in “Tool to run”">

14. after: type “Inbox/p7k3q/deleted-p7k3q.txt” into “Path in the home folder”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Inbox/p7k3q/deleted-p7k3q.txt” into “Path in the home folder”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 60 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 60 s">

**The screen it ended on**, after: type “polar bear ice” into “Search files by meaning”

<img src="final.png" width="512" alt="a deleted file disappears from the results: the final screen">
