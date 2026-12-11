# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** After the click on the third result (deposit-refund.txt) that row was chosen and the details pane showed deposit-refund.txt. After the double-click, the desktop tools report "Opened by the app: …/home/Documents/deposit-refund.txt", and the Valafind window is gone; the desktop shows only the panel, so the launcher closed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a click chooses a result, a double click opens it
Given three results
When the user clicks the third
Then it is chosen and the details pane shows it
When the user double-clicks it
Then it is opened and the launcher closes
```

**Test data**

- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The lease for the flat on Elm Street, w…” into “Contents”
- typed “Documents/lease-renewal.txt” into “Path in the home folder, such as Docume…”
- typed “Renewal of the flat lease on Elm Street…” into “Contents”
- typed “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”
- typed “Refund of the deposit for the flat on E…” into “Contents”
- typed “lease deposit for the flat on Elm Street” into “Search files by meaning”
- ~/Documents/lease-deposit.txt about the lease and deposit for the flat on Elm Street
- ~/Documents/lease-renewal.txt about renewing the flat lease on Elm Street
- ~/Documents/deposit-refund.txt about the 900-euro deposit refund for the Elm Street flat
- a search for "lease deposit for the flat on Elm Street" giving these three results

**Steps** (21)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The lease for the flat on Elm Street, w…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The lease for the flat on Elm Street, w…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/lease-renewal.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/lease-renewal.txt” into “Path in the home folder, such as Docume…”">

5. before: type “Renewal of the flat lease on Elm Street…” into “Contents”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Renewal of the flat lease on Elm Street…” into “Contents”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”">

8. before: type “Refund of the deposit for the flat on E…” into “Contents”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Refund of the deposit for the flat on E…” into “Contents”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: wait 2 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 2 s">

12. before: click “deposit-refund.txt”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “deposit-refund.txt”">

13. before: click “Refund of the deposit for the flat on E…”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Refund of the deposit for the flat on E…”">

14. before: click “Double-click the next click”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Double-click the next click”">

15. before: click “Refund of the deposit for the flat on E…”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Refund of the deposit for the flat on E…”">

16. 👁 watched, 0.5 s after click “Refund of the deposit for the flat on E…”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 0.5 s after click “Refund of the deposit for the flat on E…”">

17. 👁 watched, 1 s after click “Refund of the deposit for the flat on E…”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 1 s after click “Refund of the deposit for the flat on E…”">

18. 👁 watched, 1.5 s after click “Refund of the deposit for the flat on E…”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 1.5 s after click “Refund of the deposit for the flat on E…”">

19. 👁 watched, 2 s after click “Refund of the deposit for the flat on E…”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 2 s after click “Refund of the deposit for the flat on E…”">

20. 👁 watched, 2.5 s after click “Refund of the deposit for the flat on E…”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 2.5 s after click “Refund of the deposit for the flat on E…”">

21. 👁 watched, 3 s after click “Refund of the deposit for the flat on E…”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 3 s after click “Refund of the deposit for the flat on E…”">

**The screen it ended on**

<img src="final.png" width="480" alt="a click chooses a result, a double click opens it: the final screen">
