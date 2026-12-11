# WatchChanges · an edited file is found by its new text

✅ **Holds.** After the file was overwritten and the search box was left empty for 60 s, searching "mushroom risotto" lists "edited-k7q2.txt" (~/Inbox/k7q2, 0.81) with the excerpt "a recipe for mushroom risotto with parmesan", where "mushroom risotto" is highlighted.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an edited file is found by its new text
Given "Inbox/<id>/edited-<id>.txt" says "notes about a chess tournament" and is listed when searching for it
When the user replaces its text with "a recipe for mushroom risotto with parmesan" and leaves the search box empty
for a minute
Then searching for "mushroom risotto" lists "edited-<id>.txt" with "mushroom risotto" in its excerpt
```

**Test data**

- typed “Inbox/k7q2/edited-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “notes about a chess tournament” into “Contents”
- typed “chess tournament” into “Search files by meaning”
- typed “a recipe for mushroom risotto with parm…” into “Contents”
- typed “mushroom risotto” into “Search files by meaning”
- ~/Inbox/k7q2/edited-k7q2.txt, first saved with "notes about a chess tournament" and listed for "chess tournament", then overwritten with "a recipe for mushroom risotto with parmesan"

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/k7q2/edited-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/k7q2/edited-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “notes about a chess tournament” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “notes about a chess tournament” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “chess tournament” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “chess tournament” into “Search files by meaning”">

5. before: wait 5 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 5 s">

6. before: type “a recipe for mushroom risotto with parm…” into “Contents”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “a recipe for mushroom risotto with parm…” into “Contents”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “” into “Search files by meaning”">

9. before: press Control+a on “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: before: press Control+a on “Search files by meaning”">

10. before: press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: press Backspace on “Search files by meaning”">

11. before: press Escape on “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: press Escape on “Search files by meaning”">

12. before: wait 60 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 60 s">

13. before: click “Tray icon”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Tray icon”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: wait 2 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="an edited file is found by its new text: the final screen">
