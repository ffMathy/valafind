# WatchChanges · a renamed file is found under its new name only

✅ **Holds.** After the rename and about a minute with an empty search box, searching "volcano eruption" shows "1 result": after-k7q2.txt in ~/Inbox/k7q2, with the volcano excerpt. before-k7q2.txt is not listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a renamed file is found under its new name only
Given "Inbox/<id>/before-<id>.txt" about a volcano eruption is listed when searching for it
When the user renames it to "after-<id>.txt" and leaves the search box empty for a minute
Then searching for "volcano eruption" lists "after-<id>.txt" and no longer "before-<id>.txt"
```

**Test data**

- typed “Inbox/k7q2/before-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “A report on the volcano eruption: lava …” into “Contents”
- typed “volcano eruption” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/k7q2/before-k7q2.txt” into “Path in the home folder”
- typed “Inbox/k7q2/after-k7q2.txt” into “New path in the home folder”
- a text file ~/Inbox/k7q2/before-k7q2.txt about a volcano eruption, renamed to ~/Inbox/k7q2/after-k7q2.txt

**Steps** (15)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2/before-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2/before-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “A report on the volcano eruption: lava …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “A report on the volcano eruption: lava …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “volcano eruption” into “Search files by meaning”">

6. after: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “” into “Search files by meaning”">

7. after: press Control+a on “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Control+a on “Search files by meaning”">

8. after: press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Backspace on “Search files by meaning”">

9. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Rename a file” in “Tool to run”">

10. after: type “Inbox/k7q2/before-k7q2.txt” into “Path in the home folder”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Inbox/k7q2/before-k7q2.txt” into “Path in the home folder”">

11. after: type “Inbox/k7q2/after-k7q2.txt” into “New path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Inbox/k7q2/after-k7q2.txt” into “New path in the home folder”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

**The screen it ended on**, after: type “volcano eruption” into “Search files by meaning”

<img src="final.png" width="512" alt="a renamed file is found under its new name only: the final screen">
