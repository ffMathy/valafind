# WatchChanges · a moved folder takes its files along

✅ **Holds.** After moving the folder Inbox/k7m2/Old to Inbox/k7m2/New and leaving the search box empty for a minute, searching for "desert caravan" lists "moved-k7m2.txt" under "~/Inbox/k7m2/New" (1 result, no entry under the old folder); the preview pane shows the same path.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a moved folder takes its files along
Given a folder "Inbox/<id>/Old" holding "moved-<id>.txt" about a desert caravan, listed under "~/Inbox/<id>/Old"
When the user moves the folder to "Inbox/<id>/New" and leaves the search box empty for a minute
Then searching for "desert caravan" lists "moved-<id>.txt" under "~/Inbox/<id>/New"
```

**Test data**

- typed “Inbox/k7m2/Old/moved-k7m2.txt” into “Path in the home folder, such as Docume…”
- typed “A desert caravan of camels crossed the …” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/k7m2/Old” into “Path in the home folder”
- typed “Inbox/k7m2/New” into “New path in the home folder”
- a text file Inbox/k7m2/Old/moved-k7m2.txt: "A desert caravan of camels crossed the sand dunes at dawn, carrying salt and spices to the distant oasis."
- the folder Inbox/k7m2/Old moved to Inbox/k7m2/New with the 'Rename a file' desktop tool

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7m2/Old/moved-k7m2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7m2/Old/moved-k7m2.txt” into “Path in the home folder, such as Docume…”">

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

10. after: type “Inbox/k7m2/Old” into “Path in the home folder”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Inbox/k7m2/Old” into “Path in the home folder”">

11. after: type “Inbox/k7m2/New” into “New path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Inbox/k7m2/New” into “New path in the home folder”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 3 s">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

**The screen it ended on**, after: type “desert caravan” into “Search files by meaning”

<img src="final.png" width="512" alt="a moved folder takes its files along: the final screen">
