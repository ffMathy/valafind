# SearchFiles · a blank question shows the hint again

✅ **Holds.** With the question "deposit for the apartment", the list showed lease.txt (0.80) and the details pane. After selecting all and pressing Backspace the search box is empty, the result row and details pane are gone, and the launcher shows "Search your files by meaning" with its hint text.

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
- typed “The tenant pays a deposit equal to thre…” into “Contents”
- typed “deposit for the apartment” into “Search files by meaning”
- a text file ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent, 36,000 kr in total, before moving into the apartment."

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “deposit for the apartment” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “deposit for the apartment” into “Search files by meaning”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. 👁 watched, 0.5 s after type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after type “” into “Search files by meaning”">

8. 👁 watched, 1.1 s after type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after type “” into “Search files by meaning”">

9. 👁 watched, 1.6 s after type “” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.6 s after type “” into “Search files by meaning”">

10. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, press Control+a on “Search files by meaning”">

11. after: type “” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “” into “Search files by meaning”">

12. 👁 watched, 0.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.6 s after press Backspace on “Search files by meaning”">

13. 👁 watched, 1.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.1 s after press Backspace on “Search files by meaning”">

14. 👁 watched, 1.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.6 s after press Backspace on “Search files by meaning”">

15. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

16. 👁 watched, 2.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2.5 s after press Backspace on “Search files by meaning”">

17. 👁 watched, type “deposit for the apartment” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, type “deposit for the apartment” into “Search files by meaning”">

18. 👁 watched, 1.1 s after type “deposit for the apartment” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after type “deposit for the apartment” into “Search files by meaning”">

19. 👁 watched, 2.1 s after type “deposit for the apartment” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after type “deposit for the apartment” into “Search files by meaning”">

20. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, press Control+a on “Search files by meaning”">

21. after: press Backspace on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: press Backspace on “Search files by meaning”">

22. 👁 watched, 0.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 0.5 s after press Backspace on “Search files by meaning”">

23. 👁 watched, 1.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.1 s after press Backspace on “Search files by meaning”">

24. 👁 watched, 1.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.5 s after press Backspace on “Search files by meaning”">

25. 👁 watched, 2.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.1 s after press Backspace on “Search files by meaning”">

26. 👁 watched, 2.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.5 s after press Backspace on “Search files by meaning”">

27. 👁 watched, 3.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3.1 s after press Backspace on “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
