# WatchChanges · a file emptied by the user disappears from the results

✅ **Holds.** Before the change, searching "jazz trumpet solo" listed emptied-k7m2.txt. After the file was saved empty (kept in place) and the search box was left empty for a minute, the same search shows "0 results" and "No matching files", so emptied-k7m2.txt is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a file emptied by the user disappears from the results
Given "Inbox/<id>/emptied-<id>.txt" about a jazz trumpet solo is listed when searching for it
When the user empties the file, keeping it, and leaves the search box empty for a minute
Then searching for "jazz trumpet solo" no longer lists "emptied-<id>.txt"
```

**Test data**

- typed “Inbox/k7m2/emptied-k7m2.txt” into “Path in the home folder, such as Docume…”
- typed “A jazz trumpet solo: the trumpeter impr…” into “Contents”
- typed “jazz trumpet solo” into “Search files by meaning”
- ~/Inbox/k7m2/emptied-k7m2.txt, a text file about a jazz trumpet solo, later saved again with empty contents

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7m2/emptied-k7m2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7m2/emptied-k7m2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A jazz trumpet solo: the trumpeter impr…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A jazz trumpet solo: the trumpeter impr…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”">

6. 👁 watched, 4 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 4 s after type “jazz trumpet solo” into “Search files by meaning”">

7. 👁 watched, 6 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 6 s after type “jazz trumpet solo” into “Search files by meaning”">

8. 👁 watched, 8 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 8 s after type “jazz trumpet solo” into “Search files by meaning”">

9. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, type “” into “Search files by meaning”">

10. after: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “jazz trumpet solo” into “Search files by meaning”">

11. after: press Control+a on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Control+a on “Search files by meaning”">

12. after: press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Backspace on “Search files by meaning”">

13. after: type “” into “Contents”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “” into “Contents”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. 👁 watched, 1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1 s after type “jazz trumpet solo” into “Search files by meaning”">

18. 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”">

19. 👁 watched, 3.1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after type “jazz trumpet solo” into “Search files by meaning”">

20. 👁 watched, 4 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 4 s after type “jazz trumpet solo” into “Search files by meaning”">

21. 👁 watched, 5.1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 5.1 s after type “jazz trumpet solo” into “Search files by meaning”">

**The screen it ended on**, after: type “jazz trumpet solo” into “Search files by meaning”

<img src="final.png" width="512" alt="a file emptied by the user disappears from the results: the final screen">
