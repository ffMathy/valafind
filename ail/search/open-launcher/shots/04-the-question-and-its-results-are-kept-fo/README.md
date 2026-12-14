# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** Reopened with Ctrl+Alt+Space after Esc, the launcher showed the question "tractor parts for the workshop" selected, with the same 1 result (workshop-tractor-parts.txt) still chosen. Typing "p" then left the search box showing just "p", so typing replaces the question.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the question and its results are kept for the next time
Given the user searched for something and closed the launcher with Esc
When the user presses Ctrl+Alt+Space
Then the launcher shows the same question, selected, and the same results with the same one chosen
And typing replaces the question
```

**Test data**

- typed “tractor parts for the workshop” into “Search files by meaning”
- typed “Documents/workshop-tractor-parts.txt” into “Path in the home folder, such as Docume…”
- typed “Line 1 lists tractor parts for the work…” into “Contents”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “p” into “Keys to hold, such as ctrl+v”
- a text file ~/Documents/workshop-tractor-parts.txt with four lines about tractor parts, found by the search "tractor parts for the workshop"

**Steps** (19)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “tractor parts for the workshop” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/workshop-tractor-parts.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/workshop-tractor-parts.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Line 1 lists tractor parts for the work…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Line 1 lists tractor parts for the work…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “tractor parts for the workshop” into “Search files by meaning”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 8 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 8 s">

10. after: wait 10 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 10 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

15. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “tractor parts for the workshop” into “Search files by meaning”">

16. after: press Escape on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Escape on “Search files by meaning”">

17. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “p” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “p” into “Keys to hold, such as ctrl+v”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
