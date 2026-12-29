# LauncherMessages · a search on the way from the hint

✅ **Holds.** With 3 files indexed ("Up to date") and the hint "Search your files by meaning" shown, typing a question changed the hint's title to "Searching…" (watched screens 14 and 15) while the first search had not answered; it was then replaced by the results ("3 results · 486 ms", lease.txt first).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search on the way from the hint
Given a few files are indexed, so a search reads the question with the model and takes a moment
And the hint is shown
When the user types and the first search has not answered yet
Then the hint's title reads "Searching…" until the results come
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “This lease agreement covers the apartme…” into “Contents”
- typed “Documents/recipe.txt” into “Path in the home folder, such as Docume…”
- typed “A recipe for tomato soup: roast the tom…” into “Contents”
- typed “Documents/tractor.txt” into “Path in the home folder, such as Docume…”
- typed “The tractor manual explains how to chan…” into “Contents”
- typed “how much deposit do I pay for the apart…” into “Search files by meaning”
- ~/Documents/lease.txt: a text about an apartment lease and its negotiated deposit
- ~/Documents/recipe.txt: a tomato soup recipe
- ~/Documents/tractor.txt: a text about tractor maintenance

**Steps** (27)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “This lease agreement covers the apartme…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “This lease agreement covers the apartme…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/recipe.txt” into “Path in the home folder, such as Docume…”">

6. after: type “A recipe for tomato soup: roast the tom…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “A recipe for tomato soup: roast the tom…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “Documents/tractor.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/tractor.txt” into “Path in the home folder, such as Docume…”">

10. after: type “The tractor manual explains how to chan…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “The tractor manual explains how to chan…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 3 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 3 s">

13. 👁 watched, 0.2 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.2 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

14. 👁 watched, 0.4 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.4 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

15. 👁 watched, 0.6 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

16. 👁 watched, 0.8 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 0.8 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

17. 👁 watched, 1.1 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.1 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

18. 👁 watched, 1.2 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.2 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

19. 👁 watched, 1.5 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.5 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

20. 👁 watched, 1.7 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.7 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

21. 👁 watched, 1.9 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.9 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

22. 👁 watched, 2.1 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

23. 👁 watched, 2.3 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.3 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

24. 👁 watched, 2.5 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.5 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

25. 👁 watched, 2.6 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.6 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

26. 👁 watched, 2.8 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.8 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

27. 👁 watched, 3.1 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 3.1 s after type “how much deposit do I pay for the apart…” into “Search files by meaning”">

**The screen it ended on**, after: type “how much deposit do I pay for the apart…” into “Search files by meaning”

<img src="final.png" width="512" alt="a search on the way from the hint: the final screen">
