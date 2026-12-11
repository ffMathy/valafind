# WatchChanges · a moved folder takes its files along

✅ **Holds.** After moving the folder Inbox/k7q2/Old to Inbox/k7q2/New and waiting over a minute, searching "desert caravan" lists "moved-k7q2.txt" with location "~/Inbox/k7q2/New · Today 08:07". The preview panel also shows "~/Inbox/k7q2/New".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a moved folder takes its files along
Given a folder "Inbox/<id>/Old" holding "moved-<id>.txt" about a desert caravan, listed under "~/Inbox/<id>/Old"
When the user moves the folder to "Inbox/<id>/New" and leaves the search box empty for a minute
Then searching for "desert caravan" lists "moved-<id>.txt" under "~/Inbox/<id>/New"
```

**Test data**

- typed “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “A desert caravan of camels crossed the …” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/k7q2/Old” into “Path in the home folder”
- typed “Inbox/k7q2/New” into “New path in the home folder”
- a text file Inbox/k7q2/Old/moved-k7q2.txt about a desert caravan of camels, first listed under ~/Inbox/k7q2/Old
- the folder Inbox/k7q2/Old moved to Inbox/k7q2/New with the Rename a file desktop tool

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A desert caravan of camels crossed the …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A desert caravan of camels crossed the …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “desert caravan” into “Search files by meaning”">

5. before: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “desert caravan” into “Search files by meaning”">

6. before: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “” into “Search files by meaning”">

7. before: press Delete on “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: press Delete on “Search files by meaning”">

8. before: press Escape on “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: press Escape on “Search files by meaning”">

9. before: choose “Rename a file” in “Tool to run”<br>
   <img src="step-09.png" width="320" alt="step 9: before: choose “Rename a file” in “Tool to run”">

10. before: type “Inbox/k7q2/Old” into “Path in the home folder”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Inbox/k7q2/Old” into “Path in the home folder”">

11. before: type “Inbox/k7q2/New” into “New path in the home folder”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Inbox/k7q2/New” into “New path in the home folder”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 60 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 60 s">

14. before: click “Tray icon”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Tray icon”">

15. before: wait 1.5 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 1.5 s">

16. before: type “” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a moved folder takes its files along: the final screen">
