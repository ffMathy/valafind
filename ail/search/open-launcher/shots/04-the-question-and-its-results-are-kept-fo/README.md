# OpenLauncher · the question and its results are kept for the next time

✅ **Holds.** After Esc closed the launcher, one press of Ctrl+Alt+Space showed it again with the same question "lease deposit", selected, and the same 2 results (lease.txt 0.79, rental.txt 0.73) with rental.txt still chosen. Typing "r" then replaced the question: the search box shows only "r", and the results were updated for it (rental.txt 0.68, lease.txt 0.60).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the question and its results are kept for the next time
Given the user searched for something and closed the launcher with Esc
When the user presses Ctrl+Alt+Space
Then the launcher shows the same question, selected, and the same results with the same one chosen
And typing replaces the question
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “Apartment lease agreement. The tenant a…” into “Contents”
- typed “Documents/rental.txt” into “Path in the home folder, such as Docume…”
- typed “Rental contract for a house. The renter…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- Documents/lease.txt: a text file about an apartment lease agreement and its deposit
- Documents/rental.txt: a text file about a rental contract for a house and its security deposit
- a search for "lease deposit" with the second result, rental.txt, chosen, then closed with Esc

**Steps** (20)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Apartment lease agreement. The tenant a…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Apartment lease agreement. The tenant a…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/rental.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/rental.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Rental contract for a house. The renter…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Rental contract for a house. The renter…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “lease deposit” into “Search files by meaning”">

10. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press ArrowDown on “Search files by meaning”">

11. after: press Escape on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Escape on “Search files by meaning”">

12. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

13. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.5 s after click “Tap”">

14. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Tap”">

15. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Tap”">

16. 👁 watched, press r on “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, press r on “Search files by meaning”">

17. 👁 watched, 0.5 s after press r on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after press r on “Search files by meaning”">

18. 👁 watched, 1 s after press r on “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after press r on “Search files by meaning”">

19. 👁 watched, 1.6 s after press r on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after press r on “Search files by meaning”">

20. 👁 watched, 2 s after press r on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2 s after press r on “Search files by meaning”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the question and its results are kept for the next time: the final screen">
