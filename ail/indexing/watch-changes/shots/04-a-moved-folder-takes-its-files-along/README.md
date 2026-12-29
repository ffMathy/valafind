# WatchChanges · a moved folder takes its files along

✅ **Holds.** After the folder was moved and the search box was left empty for a minute, searching for "desert caravan" lists "moved-k7q2.txt" under "~/Inbox/k7q2/New" (1 result, and the details pane shows the same folder); nothing is listed under "~/Inbox/k7q2/Old" any more.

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
- typed “A desert caravan of camels crosses the …” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/k7q2/Old” into “Path in the home folder”
- typed “Inbox/k7q2/New” into “New path in the home folder”
- a text file Inbox/k7q2/Old/moved-k7q2.txt in the home folder, about a desert caravan of camels crossing the sand dunes
- the folder Inbox/k7q2/Old moved to Inbox/k7q2/New

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A desert caravan of camels crosses the …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A desert caravan of camels crosses the …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “desert caravan” into “Search files by meaning”">

6. after: wait 5 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 5 s">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. after: click “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Search files by meaning”">

9. after: press Control+a on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Control+a on “Search files by meaning”">

10. after: press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Backspace on “Search files by meaning”">

11. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Rename a file” in “Tool to run”">

12. after: type “Inbox/k7q2/Old” into “Path in the home folder”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Inbox/k7q2/Old” into “Path in the home folder”">

13. after: type “Inbox/k7q2/New” into “New path in the home folder”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Inbox/k7q2/New” into “New path in the home folder”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

18. after: wait 15 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 15 s">

**The screen it ended on**, after: type “desert caravan” into “Search files by meaning”

<img src="final.png" width="512" alt="a moved folder takes its files along: the final screen">
