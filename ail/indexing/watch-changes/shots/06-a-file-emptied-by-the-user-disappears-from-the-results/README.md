# WatchChanges · a file emptied by the user disappears from the results

✅ **Holds.** Before the change, searching "jazz trumpet solo" listed emptied-q7k2.txt. I then saved the file with empty contents, cleared the search box and waited 60 s. The same search now shows "0 results · 1 ms" and "No matching files", so emptied-q7k2.txt is no longer listed.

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
- typed “Notes on a jazz trumpet solo: the trump…” into “Contents”
- typed “jazz trumpet solo” into “Search files by meaning”
- a text file ~/Inbox/q7k2/emptied-q7k2.txt with notes on a jazz trumpet solo, later saved empty (kept, not deleted)

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/q7k2/emptied-q7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/q7k2/emptied-q7k2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Notes on a jazz trumpet solo: the trump…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes on a jazz trumpet solo: the trump…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “jazz trumpet solo” into “Search files by meaning”">

5. 👁 watched, 1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “jazz trumpet solo” into “Search files by meaning”">

6. 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”">

7. 👁 watched, 3 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after type “jazz trumpet solo” into “Search files by meaning”">

8. 👁 watched, type “” into “Contents”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, type “” into “Contents”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: type “” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “” into “Search files by meaning”">

11. before: press Control+a on “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: press Control+a on “Search files by meaning”">

12. before: press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: press Backspace on “Search files by meaning”">

13. before: press Delete on “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: before: press Delete on “Search files by meaning”">

14. before: type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “jazz trumpet solo” into “Search files by meaning”">

15. 👁 watched, 1 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1 s after type “jazz trumpet solo” into “Search files by meaning”">

16. 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2 s after type “jazz trumpet solo” into “Search files by meaning”">

17. 👁 watched, 3 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 3 s after type “jazz trumpet solo” into “Search files by meaning”">

18. 👁 watched, 4 s after type “jazz trumpet solo” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 4 s after type “jazz trumpet solo” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a file emptied by the user disappears from the results: the final screen">
