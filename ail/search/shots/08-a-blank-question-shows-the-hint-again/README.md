# SearchFiles · a blank question shows the hint again

✅ **Holds.** After 'how much was the deposit' had shown results, I deleted the question (Ctrl+A, Backspace). The search box is now empty, no result rows remain, and the launcher shows "Search your files by meaning" with its hint text. I only tested deleting the question, not typing only spaces.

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
- ~/Documents/lease.txt with "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."

**Steps** (9)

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

8. after: press Control+a on “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: press Control+a on “Search files by meaning”">

9. after: press Backspace on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Backspace on “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
