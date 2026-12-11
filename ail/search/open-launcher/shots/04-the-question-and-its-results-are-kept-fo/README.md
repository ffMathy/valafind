# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** After Esc and Ctrl+Alt+Space the launcher showed the same question, selected, with the same 2 results and rental-notes.txt still chosen. Pressing 'w' replaced the question: the search box now reads "w".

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

- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Elm Str…” into “Contents”
- typed “Documents/rental-notes.txt” into “Path in the home folder, such as Docume…”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- ~/Documents/lease-deposit.txt with a sentence about the Elm Street lease deposit
- ~/Documents/rental-notes.txt with the same sentence
- a search for 'the lease where we negotiated the deposit', with the second result, rental-notes.txt, chosen before pressing Esc

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: wait 2 s<br>
   <img src="step-02.png" width="512" alt="step 2: after: wait 2 s">

3. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Lease agreement for the flat on Elm Str…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/rental-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/rental-notes.txt” into “Path in the home folder, such as Docume…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 4 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 4 s">

9. after: wait 5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 5 s">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. after: wait 10 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 10 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: click “Index status and preferences”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Index status and preferences”">

14. after: wait 20 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 20 s">

15. after: click “Cancel”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Cancel”">

16. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

17. after: click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tap”">

18. after: wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1.5 s">

19. after: click “Index status and preferences”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Index status and preferences”">

20. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: press ArrowDown on “Search files by meaning”">

21. after: click “Cancel”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Cancel”">

22. after: click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Tap”">

23. after: wait 1.5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 1.5 s">

24. after: click “rental-notes.txt”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “rental-notes.txt”">

25. after: press Escape on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press Escape on “Search files by meaning”">

26. after: click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: after: click “Tap”">

27. after: wait 1.5 s<br>
   <img src="step-27.png" width="512" alt="step 27: after: wait 1.5 s">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
