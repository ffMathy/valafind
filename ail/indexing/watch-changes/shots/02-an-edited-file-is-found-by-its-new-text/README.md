# WatchChanges · an edited file is found by its new text

✅ **Holds.** After the file's text was replaced and the search box was left empty for a minute, searching for "mushroom risotto" shows 1 result: "edited-k7m2.txt" in ~/Inbox/k7m2, with the excerpt "a recipe for mushroom risotto with parmesan" and "mushroom risotto" highlighted.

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

- typed “Inbox/k7m2/edited-k7m2.txt” into “Path in the home folder, such as Docume…”
- typed “notes about a chess tournament” into “Contents”
- typed “chess tournament” into “Search files by meaning”
- typed “a recipe for mushroom risotto with parm…” into “Contents”
- typed “mushroom risotto” into “Search files by meaning”
- Inbox/k7m2/edited-k7m2.txt saying "notes about a chess tournament", listed when searching for "chess tournament"
- the same file saved again with "a recipe for mushroom risotto with parmesan"

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7m2/edited-k7m2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7m2/edited-k7m2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “notes about a chess tournament” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “notes about a chess tournament” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 10 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 10 s">

6. after: type “chess tournament” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “chess tournament” into “Search files by meaning”">

7. after: wait 4 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 4 s">

8. after: type “a recipe for mushroom risotto with parm…” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “a recipe for mushroom risotto with parm…” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “” into “Search files by meaning”">

11. after: wait 2 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 2 s">

12. after: press Control+a on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Control+a on “Search files by meaning”">

13. after: press Backspace on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Backspace on “Search files by meaning”">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: wait 15 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 15 s">

16. 👁 watched, 1.1 s after type “mushroom risotto” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after type “mushroom risotto” into “Search files by meaning”">

17. 👁 watched, 2 s after type “mushroom risotto” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after type “mushroom risotto” into “Search files by meaning”">

18. 👁 watched, 3 s after type “mushroom risotto” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after type “mushroom risotto” into “Search files by meaning”">

19. 👁 watched, 4 s after type “mushroom risotto” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 4 s after type “mushroom risotto” into “Search files by meaning”">

**The screen it ended on**, after: type “mushroom risotto” into “Search files by meaning”

<img src="final.png" width="512" alt="an edited file is found by its new text: the final screen">
