# SearchFiles · a blank question shows the hint again

✅ **Holds.** With results shown for "deposit", deleting the question emptied the field, the results went and "Search your files by meaning" was shown. After searching "deposit" again, replacing it with three spaces did the same: no results are listed and the hint "Search your files by meaning" is shown.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a blank question shows the hint again
Given results are shown
When the user deletes the question, or types only spaces
Then the results go and "Search your files by meaning" is shown
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a deposit of three mont…” into “Contents”
- typed “deposit” into “Search files by meaning”
- typed “BackSpace” into “Keys to hold, such as ctrl+v”
- typed “   ” into “Search files by meaning”
- a text file Documents/lease.txt: "The tenant pays a deposit of three months rent for the apartment, 36,000 kr in total."
- a search for "deposit", made twice, so that results were shown before each blank question

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit of three mont…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit of three mont…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 5 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 5 s">

6. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “deposit” into “Search files by meaning”">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. after: press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Backspace on “Search files by meaning”">

9. 👁 watched, 0.5 s after press Backspace<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 0.5 s after press Backspace">

10. 👁 watched, 1 s after press Backspace<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1 s after press Backspace">

11. 👁 watched, 1.5 s after press Backspace<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1.5 s after press Backspace">

12. 👁 watched, 2 s after press Backspace<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after press Backspace">

13. after: press Backspace<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Backspace">

14. after: type “BackSpace” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “BackSpace” into “Keys to hold, such as ctrl+v”">

15. after: press Control+a on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press Control+a on “Search files by meaning”">

16. 👁 watched, 0.8 s after press Backspace<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.8 s after press Backspace">

17. 👁 watched, 1.5 s after press Backspace<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after press Backspace">

18. 👁 watched, 2.3 s after press Backspace<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.3 s after press Backspace">

19. 👁 watched, 3.1 s after press Backspace<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 3.1 s after press Backspace">

20. after: press Backspace<br>
   <img src="step-20.png" width="512" alt="step 20: after: press Backspace">

21. 👁 watched, 1 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after type “deposit” into “Search files by meaning”">

22. 👁 watched, 2 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after type “deposit” into “Search files by meaning”">

23. 👁 watched, type “   ” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, type “   ” into “Search files by meaning”">

24. 👁 watched, 1 s after type “   ” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1 s after type “   ” into “Search files by meaning”">

25. 👁 watched, 2 s after type “   ” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2 s after type “   ” into “Search files by meaning”">

26. 👁 watched, 3 s after type “   ” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after type “   ” into “Search files by meaning”">

**The screen it ended on**, after: type “deposit” into “Search files by meaning”

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
