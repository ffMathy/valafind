# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** Before Esc the question was "tractor parts for the workshop" and the second result, workshop-tractor-parts.txt, was chosen. After Esc and Ctrl+Alt+Space the launcher came back with the same question highlighted (selected), the same 2 results, and workshop-tractor-parts.txt still chosen in the list and preview. Pressing p then left the search box reading just "p", so typing replaced the question.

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
- typed “Documents/barn-tractor-spares.txt” into “Path in the home folder, such as Docume…”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- ~/Documents/workshop-tractor-parts.txt, a text file about workshop tractor parts (hydraulic pump, clutch plate, PTO shaft, fuel filter)
- ~/Documents/barn-tractor-spares.txt, a text file about barn tractor spares (spare tyres, drive belt, oil filter, seat cushion)

**Steps** (26)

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

6. after: type “Documents/barn-tractor-spares.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/barn-tractor-spares.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Line 1 lists tractor parts for the work…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Line 1 lists tractor parts for the work…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. after: wait 10 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 10 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “tractor parts for the workshop” into “Search files by meaning”">

14. after: wait 2 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 2 s">

15. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowDown on “Search files by meaning”">

16. after: press Escape on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: press Escape on “Search files by meaning”">

17. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

18. after: click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Tap”">

19. after: press p on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press p on “Search files by meaning”">

20. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “tractor parts for the workshop” into “Search files by meaning”">

21. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: press ArrowDown on “Search files by meaning”">

22. after: press Escape on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press Escape on “Search files by meaning”">

23. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.5 s after click “Tap”">

24. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Tap”">

25. 👁 watched, press p on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, press p on “Search files by meaning”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
