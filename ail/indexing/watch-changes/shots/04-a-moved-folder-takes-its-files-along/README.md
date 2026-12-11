# WatchChanges · a moved folder takes its files along

✅ **Holds.** Before the move, searching "desert caravan" listed moved-k7m2.txt under ~/Inbox/k7m2/Old. After the folder was moved to Inbox/k7m2/New (tool: "done (moved to ~/Inbox/k7m2/New)"), searching "desert caravan" lists moved-k7m2.txt under "~/Inbox/k7m2/New · Today 06:51", and its details pane also shows ~/Inbox/k7m2/New. For a short time during reindexing the search showed 0 results; it came back once the index was up to date.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a moved folder takes its files along
Given a folder "Inbox/<id>/Old" holding "moved-<id>.txt" about a desert caravan, listed under "~/Inbox/<id>/Old"
When the user moves the folder to "Inbox/<id>/New"
Then searching for "desert caravan" lists "moved-<id>.txt" under "~/Inbox/<id>/New"
```

**Test data**

- typed “Inbox/k7m2/Old/moved-k7m2.txt” into “Path in the home folder, such as Docume…”
- typed “A desert caravan of camels crossed the …” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/k7m2/Old” into “Path in the home folder”
- typed “Inbox/k7m2/New” into “New path in the home folder”
- folder ~/Inbox/k7m2/Old holding moved-k7m2.txt: "A desert caravan of camels crossed the sand dunes at dawn…"
- that folder moved to ~/Inbox/k7m2/New

**Steps** (27)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/k7m2/Old/moved-k7m2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/k7m2/Old/moved-k7m2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A desert caravan of camels crossed the …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A desert caravan of camels crossed the …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “desert caravan” into “Search files by meaning”">

5. 👁 watched, 1 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1 s after type “desert caravan” into “Search files by meaning”">

6. 👁 watched, 2 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2 s after type “desert caravan” into “Search files by meaning”">

7. 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”">

8. 👁 watched, choose “Rename a file” in “Tool to run”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, choose “Rename a file” in “Tool to run”">

9. before: type “Inbox/k7m2/Old” into “Path in the home folder”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Inbox/k7m2/Old” into “Path in the home folder”">

10. before: type “Inbox/k7m2/New” into “New path in the home folder”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Inbox/k7m2/New” into “New path in the home folder”">

11. before: click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Run tool”">

12. before: wait 4 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 4 s">

13. before: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “desert caravan” into “Search files by meaning”">

14. 👁 watched, 1.6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.6 s after type “desert caravan” into “Search files by meaning”">

15. 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”">

16. 👁 watched, 4.5 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 4.5 s after type “desert caravan” into “Search files by meaning”">

17. 👁 watched, wait 10 s<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, wait 10 s">

18. before: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “desert caravan” into “Search files by meaning”">

19. 👁 watched, 2.1 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 2.1 s after type “desert caravan” into “Search files by meaning”">

20. 👁 watched, 4 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 4 s after type “desert caravan” into “Search files by meaning”">

21. 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”">

22. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, type “” into “Search files by meaning”">

23. before: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “desert caravan” into “Search files by meaning”">

24. 👁 watched, 1.5 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 1.5 s after type “desert caravan” into “Search files by meaning”">

25. 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”">

26. 👁 watched, 4.5 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 4.5 s after type “desert caravan” into “Search files by meaning”">

27. 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a moved folder takes its files along: the final screen">
