# SearchFiles · a blank question shows the hint again

✅ **Holds.** With the question "how much was the deposit", the launcher showed lease.txt (0.75) and "1 result · 741 ms". After selecting the whole question and pressing Backspace, the box shows its placeholder. The result row and the count are gone, and the card reads "Search your files by meaning" with the description below it.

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
- typed “how much was the deposit” into “Search files by meaning”
- ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “how much was the deposit” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “how much was the deposit” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “” into “Search files by meaning”">

8. 👁 watched, 0.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after press Backspace on “Search files by meaning”">

9. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

10. 👁 watched, 1.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after press Backspace on “Search files by meaning”">

11. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
