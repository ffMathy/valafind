# ActOnResult · a click chooses a result, a double click opens it

✅ **Holds.** With three results for "deposit", one click on the third (apartment-rent.txt) highlighted it and the details pane showed apartment-rent.txt with its match and preview. After the double click the desktop says "Opened by the app: /home/user/valafind/.ail/desktop/1/state/home/Documents/apartment-rent.txt", and the launcher window is gone (only the panel with the tray icon remains).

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
- typed “The lease for the apartment: we negotia…” into “Contents”
- typed “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”
- typed “The deposit refund: the landlord return…” into “Contents”
- typed “Documents/apartment-rent.txt” into “Path in the home folder, such as Docume…”
- typed “The monthly rent for the apartment is d…” into “Contents”
- typed “deposit” into “Search files by meaning”
- ~/Documents/lease-deposit.txt: a sentence about the apartment lease and its negotiated deposit
- ~/Documents/deposit-refund.txt: a sentence about the landlord returning the deposit within two weeks
- ~/Documents/apartment-rent.txt: "The monthly rent for the apartment is due on the first, and the deposit equals three months of rent."
- the search "deposit", which listed these three files with apartment-rent.txt third

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-deposit.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease for the apartment: we negotia…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease for the apartment: we negotia…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/deposit-refund.txt” into “Path in the home folder, such as Docume…”">

6. after: type “The deposit refund: the landlord return…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “The deposit refund: the landlord return…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/apartment-rent.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/apartment-rent.txt” into “Path in the home folder, such as Docume…”">

9. after: type “The monthly rent for the apartment is d…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “The monthly rent for the apartment is d…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “deposit” into “Search files by meaning”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: click “apartment-rent.txt”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “apartment-rent.txt”">

14. after: click “Double-click the next click”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Double-click the next click”">

15. 👁 watched, 0.6 s after click “apartment-rent.txt”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “apartment-rent.txt”">

16. 👁 watched, 1 s after click “apartment-rent.txt”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “apartment-rent.txt”">

17. 👁 watched, 1.5 s after click “apartment-rent.txt”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “apartment-rent.txt”">

18. 👁 watched, 2 s after click “apartment-rent.txt”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “apartment-rent.txt”">

19. 👁 watched, 2.5 s after click “apartment-rent.txt”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.5 s after click “apartment-rent.txt”">

20. 👁 watched, 3 s after click “apartment-rent.txt”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 3 s after click “apartment-rent.txt”">

21. 👁 watched, 3.5 s after click “apartment-rent.txt”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 3.5 s after click “apartment-rent.txt”">

22. 👁 watched, 4 s after click “apartment-rent.txt”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 4 s after click “apartment-rent.txt”">

23. 👁 watched, 4.5 s after click “apartment-rent.txt”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 4.5 s after click “apartment-rent.txt”">

24. 👁 watched, 5 s after click “apartment-rent.txt”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 5 s after click “apartment-rent.txt”">

**The screen it ended on**, after: click “apartment-rent.txt”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
