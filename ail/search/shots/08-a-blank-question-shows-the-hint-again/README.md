# SearchFiles · a blank question shows the hint again

✅ **Holds.** With the lease.txt result shown for "deposit", deleting the question removed the results and showed "Search your files by meaning". After searching "deposit" again, replacing it with only a space did the same: the result list and details pane are gone and the hint "Search your files by meaning" is shown.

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
- typed “deposit” into “Search files by meaning”
- a file ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."
- the search "deposit", which listed lease.txt, made once before each way of blanking the question

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “deposit” into “Search files by meaning”">

6. after: wait 2 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 2 s">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: press Control+a on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Control+a on “Search files by meaning”">

10. 👁 watched, 0.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.5 s after press Backspace on “Search files by meaning”">

11. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

12. 👁 watched, 1.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after press Backspace on “Search files by meaning”">

13. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

14. after: press Backspace on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Backspace on “Search files by meaning”">

15. 👁 watched, 1 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after type “deposit” into “Search files by meaning”">

16. 👁 watched, 2 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after type “deposit” into “Search files by meaning”">

17. 👁 watched, 3 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after type “deposit” into “Search files by meaning”">

18. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “deposit” into “Search files by meaning”">

19. after: press Control+a on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press Control+a on “Search files by meaning”">

20. 👁 watched, 1 s after press Space on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1 s after press Space on “Search files by meaning”">

21. 👁 watched, 2 s after press Space on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2 s after press Space on “Search files by meaning”">

22. 👁 watched, 3 s after press Space on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after press Space on “Search files by meaning”">

**The screen it ended on**, after: press Space on “Search files by meaning”

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
