# WatchChanges · a moved folder takes its files along

✅ **Holds.** After the folder was moved from Inbox/mv7k2/Old to Inbox/mv7k2/New and the search box stayed empty for 60 s, searching "desert caravan" lists "moved-mv7k2.txt" under "~/Inbox/mv7k2/New · Today 09:10". The preview pane also shows the path ~/Inbox/mv7k2/New.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a moved folder takes its files along
Given a folder "Inbox/<id>/Old" holding "moved-<id>.txt" about a desert caravan, listed under "~/Inbox/<id>/Old"
When the user moves the folder to "Inbox/<id>/New" and leaves the search box empty for a minute
Then searching for "desert caravan" lists "moved-<id>.txt" under "~/Inbox/<id>/New"
```

**Test data**

- typed “Inbox/mv7k2/Old/moved-mv7k2.txt” into “Path in the home folder, such as Docume…”
- typed “A desert caravan of camels crossed the …” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/mv7k2/Old” into “Path in the home folder”
- typed “Inbox/mv7k2/New” into “New path in the home folder”
- folder Inbox/mv7k2/Old holding moved-mv7k2.txt about a desert caravan of camels, then moved to Inbox/mv7k2/New

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/mv7k2/Old/moved-mv7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/mv7k2/Old/moved-mv7k2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A desert caravan of camels crossed the …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A desert caravan of camels crossed the …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “desert caravan” into “Search files by meaning”">

6. after: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “” into “Search files by meaning”">

7. after: press Backspace on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Backspace on “Search files by meaning”">

8. after: press Control+a on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Control+a on “Search files by meaning”">

9. after: press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Backspace on “Search files by meaning”">

10. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Rename a file” in “Tool to run”">

11. after: type “Inbox/mv7k2/Old” into “Path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Inbox/mv7k2/Old” into “Path in the home folder”">

12. after: type “Inbox/mv7k2/New” into “New path in the home folder”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Inbox/mv7k2/New” into “New path in the home folder”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

**The screen it ended on**, after: type “desert caravan” into “Search files by meaning”

<img src="final.png" width="512" alt="a moved folder takes its files along: the final screen">
