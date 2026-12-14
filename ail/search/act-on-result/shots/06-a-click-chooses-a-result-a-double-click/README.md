# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** Clicking the third result (bank-deposit.txt, 0.77) highlighted it and the details pane showed bank-deposit.txt with its preview. Double-clicking it opened the file: the desktop tools report "Opened by the app: /home/user/valafind/.ail/desktop/0/state/home/Documents/bank-deposit.txt", and the launcher window is gone, leaving only the desktop.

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

- typed “deposit” into “Search files by meaning”
- typed “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “The lease deposit of 1200 euros is retu…” into “Contents”
- typed “Documents/bank-deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Bank statement: a cash deposit of 300 e…” into “Contents”
- typed “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”
- typed “Receipt: the landlord received the secu…” into “Contents”
- three text files in ~/Documents that match "deposit": lease-deposit.txt, deposit-receipt.txt and bank-deposit.txt
- searched "deposit", which gave those three results, bank-deposit.txt third

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

4. after: type “The lease deposit of 1200 euros is retu…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “The lease deposit of 1200 euros is retu…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “Documents/bank-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/bank-deposit.txt” into “Path in the home folder, such as Docume…”">

7. after: type “Bank statement: a cash deposit of 300 e…” into “Contents”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Bank statement: a cash deposit of 300 e…” into “Contents”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/deposit-receipt.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Receipt: the landlord received the secu…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Receipt: the landlord received the secu…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 5 s">

13. after: wait 10 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 10 s">

14. after: wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 15 s">

15. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “deposit” into “Search files by meaning”">

16. after: click “bank-deposit.txt”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “bank-deposit.txt”">

17. after: click “Double-click the next click”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Double-click the next click”">

18. 👁 watched, 1.1 s after click “bank-deposit.txt”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.1 s after click “bank-deposit.txt”">

19. 👁 watched, 2 s after click “bank-deposit.txt”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2 s after click “bank-deposit.txt”">

20. 👁 watched, 3 s after click “bank-deposit.txt”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “bank-deposit.txt”">

**The screen it ended on**, after: click “bank-deposit.txt”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
