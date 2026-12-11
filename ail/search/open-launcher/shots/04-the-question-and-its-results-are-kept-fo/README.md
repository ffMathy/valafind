# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** After Esc and Ctrl+Alt+Space, the launcher came back with "list of tractor parts" selected in the search box. It showed the same 2 results (workshop-tractor-parts.txt, tractor-spares.txt) with tractor-spares.txt still chosen. Tapping "x" then replaced the question: the search box now reads only "x".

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
- typed “Documents/tractor-spares.txt” into “Path in the home folder, such as Docume…”
- typed “list of tractor parts” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “x” into “Keys to hold, such as ctrl+v”
- ~/Documents/workshop-tractor-parts.txt and ~/Documents/tractor-spares.txt, each with lines saying "Line N lists tractor parts for the workshop."
- a search for "list of tractor parts" with the second result (tractor-spares.txt) chosen before closing with Esc

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: wait 2 s<br>
   <img src="step-02.png" width="512" alt="step 2: after: wait 2 s">

3. after: type “Documents/workshop-tractor-parts.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/workshop-tractor-parts.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Line 1 lists tractor parts for the work…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Line 1 lists tractor parts for the work…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/tractor-spares.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/tractor-spares.txt” into “Path in the home folder, such as Docume…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 8 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 8 s">

10. after: wait 10 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 10 s">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 20 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 20 s">

13. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “tractor parts for the workshop” into “Search files by meaning”">

14. after: type “list of tractor parts” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “list of tractor parts” into “Search files by meaning”">

15. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowDown on “Search files by meaning”">

16. after: press Escape on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Escape on “Search files by meaning”">

17. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: type “x” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “x” into “Keys to hold, such as ctrl+v”">

20. after: click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Tap”">

**The screen it ended on**, after: wait 1 s

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
