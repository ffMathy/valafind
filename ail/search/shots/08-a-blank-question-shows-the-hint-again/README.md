# SearchFiles · a blank question shows the hint again

✅ **Holds.** Results were shown first: lease.txt at 0.67 under "Best matches by meaning", "1 result · 269 ms". After I replaced the question with only spaces, the result and its details pane went away within about a second. The launcher now shows "Search your files by meaning" with the hint text, and "Up to date" in the footer.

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
- typed “   ” into “Search files by meaning”
- ~/Documents/lease.txt containing "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The tenant pays a deposit equal to thre…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “deposit” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “deposit” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

6. before: type “” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “” into “Search files by meaning”">

7. before: press Backspace on “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: before: press Backspace on “Search files by meaning”">

8. 👁 watched, 0.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 0.5 s after press Backspace on “Search files by meaning”">

9. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

10. 👁 watched, 1.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.5 s after press Backspace on “Search files by meaning”">

11. 👁 watched, type “   ” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, type “   ” into “Search files by meaning”">

12. 👁 watched, 0.5 s after type “   ” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 0.5 s after type “   ” into “Search files by meaning”">

13. 👁 watched, 1 s after type “   ” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1 s after type “   ” into “Search files by meaning”">

14. 👁 watched, 1.5 s after type “   ” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.5 s after type “   ” into “Search files by meaning”">

15. 👁 watched, 2 s after type “   ” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2 s after type “   ” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a blank question shows the hint again: the final screen">
