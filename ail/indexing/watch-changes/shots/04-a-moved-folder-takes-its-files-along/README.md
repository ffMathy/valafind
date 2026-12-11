# WatchChanges · a moved folder takes its files along

✅ **Holds.** After the folder was moved from Inbox/k7q2/Old to Inbox/k7q2/New and the search box was left empty for 60 s, searching "desert caravan" lists "moved-k7q2.txt" under "~/Inbox/k7q2/New · Today 13:57" (1 result). Its preview also shows the path ~/Inbox/k7q2/New.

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
- a text file ~/Inbox/k7q2/Old/moved-k7q2.txt about a desert caravan of camels, then its folder moved to ~/Inbox/k7q2/New

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A desert caravan of camels crossed the …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A desert caravan of camels crossed the …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “desert caravan” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. after: press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Backspace on “Search files by meaning”">

9. after: press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Backspace on “Search files by meaning”">

10. after: press Control+a on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Control+a on “Search files by meaning”">

11. after: press Backspace on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Backspace on “Search files by meaning”">

12. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Rename a file” in “Tool to run”">

13. after: type “Inbox/k7q2/Old” into “Path in the home folder”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Inbox/k7q2/Old” into “Path in the home folder”">

14. after: type “Inbox/k7q2/New” into “New path in the home folder”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “Inbox/k7q2/New” into “New path in the home folder”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 60 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 60 s">

17. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “desert caravan” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a moved folder takes its files along: the final screen">
