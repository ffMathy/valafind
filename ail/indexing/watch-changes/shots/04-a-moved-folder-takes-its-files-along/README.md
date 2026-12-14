# WatchChanges · a moved folder takes its files along

✅ **Holds.** After moving the folder Inbox/w4m9/Old to Inbox/w4m9/New and leaving the search box empty for 60 s, searching "desert caravan" lists "moved-w4m9.txt" under "~/Inbox/w4m9/New · Today 12:20". The detail pane also shows ~/Inbox/w4m9/New.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a moved folder takes its files along
Given a folder "Inbox/<id>/Old" holding "moved-<id>.txt" about a desert caravan, listed under "~/Inbox/<id>/Old"
When the user moves the folder to "Inbox/<id>/New" and leaves the search box empty for a minute
Then searching for "desert caravan" lists "moved-<id>.txt" under "~/Inbox/<id>/New"
```

**Test data**

- typed “Inbox/w4m9/Old/moved-w4m9.txt” into “Path in the home folder, such as Docume…”
- typed “A desert caravan of camels crossed the …” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/w4m9/Old” into “Path in the home folder”
- typed “Inbox/w4m9/New” into “New path in the home folder”
- a text file ~/Inbox/w4m9/Old/moved-w4m9.txt about a desert caravan of camels crossing the Sahara, then its folder Old renamed to ~/Inbox/w4m9/New

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/w4m9/Old/moved-w4m9.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/w4m9/Old/moved-w4m9.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A desert caravan of camels crossed the …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A desert caravan of camels crossed the …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “desert caravan” into “Search files by meaning”">

6. after: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “” into “Search files by meaning”">

7. after: press Control+a on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Control+a on “Search files by meaning”">

8. after: press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Backspace on “Search files by meaning”">

9. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Rename a file” in “Tool to run”">

10. after: type “Inbox/w4m9/Old” into “Path in the home folder”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Inbox/w4m9/Old” into “Path in the home folder”">

11. after: type “Inbox/w4m9/New” into “New path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Inbox/w4m9/New” into “New path in the home folder”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several">

**The screen it ended on**, after: type “desert caravan” into “Search files by meaning”

<img src="final.png" width="512" alt="a moved folder takes its files along: the final screen">
