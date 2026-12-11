# WatchChanges · a file emptied by the user disappears from the results

✅ **Holds.** Before emptying, searching "jazz trumpet solo" listed emptied-q7k2.txt (match 0.76). I then saved the file with empty contents (status "Save a text file: done (saved ~/Inbox/q7k2/emptied-q7k2.txt)") and left the search box empty for 60 s. Searching "jazz trumpet solo" again now shows "0 results" and "No matching files", so emptied-q7k2.txt is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file emptied by the user disappears from the results
Given "Inbox/<id>/emptied-<id>.txt" about a jazz trumpet solo is listed when searching for it
When the user empties the file, keeping it, and leaves the search box empty for a minute
Then searching for "jazz trumpet solo" no longer lists "emptied-<id>.txt"
```

**Test data**

- typed “Inbox/q7k2/emptied-q7k2.txt” into “Path in the home folder, such as Docume…”
- typed “A late-night jazz club set where the tr…” into “Contents”
- typed “jazz trumpet solo” into “Search files by meaning”
- ~/Inbox/q7k2/emptied-q7k2.txt, first saved with text about a late-night jazz club trumpet solo, then saved again empty (the file was kept)

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/q7k2/emptied-q7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/q7k2/emptied-q7k2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A late-night jazz club set where the tr…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A late-night jazz club set where the tr…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. after: type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “” into “Search files by meaning”">

9. after: press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Backspace on “Search files by meaning”">

10. after: press Escape on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Escape on “Search files by meaning”">

11. after: type “” into “Contents”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “” into “Contents”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tray icon”">

14. after: click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Tray icon”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a file emptied by the user disappears from the results: the final screen">
