# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** With three results for "deposit", a single click on the third highlighted it and the details pane showed "rent-deposit-letter.txt" with its match, "Why it matched" and preview. After the double click the desktop reports "Opened by the app: /home/user/valafind/.ail/desktop/0/state/home/Documents/rent-deposit-letter.txt", and the Valafind window is gone: only the empty desktop and its panel remain.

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
- typed “The lease deposit was negotiated down t…” into “Contents”
- typed “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”
- typed “The landlord refunded the deposit in fu…” into “Contents”
- typed “Documents/rent-deposit-letter.txt” into “Path in the home folder, such as Docume…”
- typed “Dear landlord, I am writing to ask when…” into “Contents”
- typed “deposit” into “Search files by meaning”
- Documents/lease-deposit.txt: a sentence about a lease deposit negotiated down to one month of rent
- Documents/deposit-refund.txt: a sentence about the landlord refunding the deposit in full
- Documents/rent-deposit-letter.txt: a letter asking the landlord when the rent deposit will be returned
- the search "deposit", which gave these three files as results, rent-deposit-letter.txt third

**Steps** (30)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease deposit was negotiated down t…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease deposit was negotiated down t…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”">

6. after: type “The landlord refunded the deposit in fu…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “The landlord refunded the deposit in fu…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “Documents/rent-deposit-letter.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/rent-deposit-letter.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Dear landlord, I am writing to ask when…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Dear landlord, I am writing to ask when…” into “Contents”">

11. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after click “Run tool”">

12. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2 s after click “Run tool”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 4 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 4 s">

15. 👁 watched, 1 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after type “deposit” into “Search files by meaning”">

16. 👁 watched, 2 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 2 s after type “deposit” into “Search files by meaning”">

17. 👁 watched, 3 s after type “deposit” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 3 s after type “deposit” into “Search files by meaning”">

18. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “deposit” into “Search files by meaning”">

19. after: click “rent-deposit-letter.txt”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “rent-deposit-letter.txt”">

20. after: click “Double-click the next click”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Double-click the next click”">

21. 👁 watched, 0.5 s after click “rent-deposit-letter.txt”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 0.5 s after click “rent-deposit-letter.txt”">

22. 👁 watched, 1 s after click “rent-deposit-letter.txt”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 1 s after click “rent-deposit-letter.txt”">

23. 👁 watched, 1.5 s after click “rent-deposit-letter.txt”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.5 s after click “rent-deposit-letter.txt”">

24. 👁 watched, 2.1 s after click “rent-deposit-letter.txt”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after click “rent-deposit-letter.txt”">

25. 👁 watched, 2.6 s after click “rent-deposit-letter.txt”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.6 s after click “rent-deposit-letter.txt”">

26. 👁 watched, 3 s after click “rent-deposit-letter.txt”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after click “rent-deposit-letter.txt”">

27. 👁 watched, 3.5 s after click “rent-deposit-letter.txt”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3.5 s after click “rent-deposit-letter.txt”">

28. 👁 watched, 4 s after click “rent-deposit-letter.txt”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 4 s after click “rent-deposit-letter.txt”">

29. 👁 watched, 4.5 s after click “rent-deposit-letter.txt”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 4.5 s after click “rent-deposit-letter.txt”">

30. 👁 watched, 5 s after click “rent-deposit-letter.txt”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 5 s after click “rent-deposit-letter.txt”">

**The screen it ended on**, after: click “rent-deposit-letter.txt”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
