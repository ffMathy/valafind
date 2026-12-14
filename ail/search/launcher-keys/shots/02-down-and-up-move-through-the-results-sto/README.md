# LauncherKeys · Down and Up move through the results, stopping at both ends

✅ **Holds.** After Down three times the third result, travel-budget-tokyo.txt, was chosen and the details pane showed it (Down 3 stayed on Tokyo, so it stops at the end). After Up three times the first row, travel-budget-lisbon.txt, is highlighted again and the pane shows travel-budget-lisbon.txt with its preview (Up 3 stayed on Lisbon, so it stops at the top).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Down and Up move through the results, stopping at both ends
Given three results
When the user presses Down three times
Then the third result is chosen, and the details pane shows it
When the user presses Up three times
Then the first result is chosen again
```

**Test data**

- typed “travel budget” into “Search files by meaning”
- typed “Documents/travel-budget-lisbon.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for Lisbon: flights 320 e…” into “Contents”
- typed “Documents/travel-budget-rome.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for Rome: flights 280 eur…” into “Contents”
- typed “Documents/travel-budget-tokyo.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for Tokyo: flights 750 eu…” into “Contents”
- three text files in ~/Documents matching "travel budget": travel-budget-lisbon.txt, travel-budget-rome.txt, travel-budget-tokyo.txt

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “travel budget” into “Search files by meaning”">

3. after: type “Documents/travel-budget-lisbon.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/travel-budget-lisbon.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Travel budget for Lisbon: flights 320 e…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Travel budget for Lisbon: flights 320 e…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/travel-budget-rome.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/travel-budget-rome.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Travel budget for Rome: flights 280 eur…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Travel budget for Rome: flights 280 eur…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Documents/travel-budget-tokyo.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/travel-budget-tokyo.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Travel budget for Tokyo: flights 750 eu…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Travel budget for Tokyo: flights 750 eu…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 5 s">

13. after: wait 8 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 8 s">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “travel budget” into “Search files by meaning”">

16. after: wait 10 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 10 s">

17. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “travel budget” into “Search files by meaning”">

18. after: wait 10 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 10 s">

19. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “travel budget” into “Search files by meaning”">

20. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: press ArrowDown on “Search files by meaning”">

21. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: press ArrowDown on “Search files by meaning”">

22. after: press ArrowUp on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: after: press ArrowUp on “Search files by meaning”">

23. after: press ArrowUp on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: press ArrowUp on “Search files by meaning”">

**The screen it ended on**, after: press ArrowUp on “Search files by meaning”

<img src="final.png" width="512" alt="Down and Up move through the results, stopping at both ends: the final screen">
