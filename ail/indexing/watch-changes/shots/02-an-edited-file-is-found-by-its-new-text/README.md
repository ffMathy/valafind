# WatchChanges · an edited file is found by its new text

✅ **Holds.** After the file was overwritten and the search box was left empty for about a minute, searching "mushroom risotto" lists "edited-k7q2.txt" (~/Inbox/k7q2, 1 result, match 0.81). Its excerpt reads "a recipe for mushroom risotto with parmesan" with "mushroom risotto" highlighted.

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

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2/edited-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2/edited-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “notes about a chess tournament” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes about a chess tournament” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “chess tournament” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “chess tournament” into “Search files by meaning”">

6. after: type “a recipe for mushroom risotto with parm…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “a recipe for mushroom risotto with parm…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “” into “Search files by meaning”">

9. after: press Control+a on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Control+a on “Search files by meaning”">

10. after: press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Backspace on “Search files by meaning”">

11. after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s, not the 60 s asked for: a wait is at most 15 s, so a longer one takes several">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

**The screen it ended on**, after: type “mushroom risotto” into “Search files by meaning”

<img src="final.png" width="512" alt="an edited file is found by its new text: the final screen">
