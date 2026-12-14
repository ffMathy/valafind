# WatchChanges · a file emptied by the user disappears from the results

✅ **Holds.** After the file was emptied and the search box was left empty for a minute, searching for "jazz trumpet solo" shows "0 results · 1 ms" and "No matching files". "emptied-q7k3.txt" is no longer listed, though it was listed before it was emptied.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file emptied by the user disappears from the results
Given "Inbox/<id>/emptied-<id>.txt" about a jazz trumpet solo is listed when searching for it
When the user empties the file, keeping it, and leaves the search box empty for a minute
Then searching for "jazz trumpet solo" no longer lists "emptied-<id>.txt"
```

**Test data**

- typed “Inbox/q7k3/emptied-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on a jazz trumpet solo: the trump…” into “Contents”
- typed “jazz trumpet solo” into “Search files by meaning”
- ~/Inbox/q7k3/emptied-q7k3.txt, saved with notes on a jazz trumpet solo, then saved again with empty contents (the file was kept)

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/q7k3/emptied-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/q7k3/emptied-q7k3.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on a jazz trumpet solo: the trump…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on a jazz trumpet solo: the trump…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “jazz trumpet solo” into “Search files by meaning”">

6. after: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “” into “Search files by meaning”">

7. after: type “” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “” into “Search files by meaning”">

10. after: press Control+a on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Control+a on “Search files by meaning”">

11. after: press Backspace on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Backspace on “Search files by meaning”">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

**The screen it ended on**, after: type “jazz trumpet solo” into “Search files by meaning”

<img src="final.png" width="512" alt="a file emptied by the user disappears from the results: the final screen">
