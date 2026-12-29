# WatchChanges · a renamed file is found under its new name only

✅ **Holds.** After the rename and a minute with the search box empty, searching for "volcano eruption" shows "1 result": "after-r7k2.txt" under ~/Inbox/r7k2. "before-r7k2.txt", which was listed for the same search before the rename, is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a renamed file is found under its new name only
Given "Inbox/<id>/before-<id>.txt" about a volcano eruption is listed when searching for it
When the user renames it to "after-<id>.txt" and leaves the search box empty for a minute
Then searching for "volcano eruption" lists "after-<id>.txt" and no longer "before-<id>.txt"
```

**Test data**

- typed “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”
- typed “The volcano eruption sent ash and lava …” into “Contents”
- typed “volcano eruption” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”
- typed “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”
- Inbox/r7k2/before-r7k2.txt, a text file about a volcano eruption ("The volcano eruption sent ash and lava high above the island, and the villagers fled as the volcano erupted through the night.")
- the same file renamed to Inbox/r7k2/after-r7k2.txt with the Rename a file tool

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The volcano eruption sent ash and lava …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The volcano eruption sent ash and lava …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “volcano eruption” into “Search files by meaning”">

6. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “Rename a file” in “Tool to run”">

7. after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Inbox/r7k2/before-r7k2.txt” into “Path in the home folder”">

8. after: type “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Inbox/r7k2/after-r7k2.txt” into “New path in the home folder”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “” into “Search files by meaning”">

11. after: type “” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “” into “Search files by meaning”">

12. after: click “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Search files by meaning”">

13. after: press Control+a on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Control+a on “Search files by meaning”">

14. after: press Backspace on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Backspace on “Search files by meaning”">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. after: wait 15 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 15 s">

17. after: type “volcano eruption” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “volcano eruption” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a renamed file is found under its new name only: the final screen">
