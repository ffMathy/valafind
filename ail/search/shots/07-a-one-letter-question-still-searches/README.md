# SearchFiles · a one-letter question still searches

❌ **Does not hold.** After typing "a" the launcher lists 3 results with scores (shopping.txt 0.68, notes.txt 0.64, lease.txt 0.62) and the footer reads "Up to date". But under "Why it matched" in "Shopping list: apples, bread, milk, coffee and a bag of rice.", the word "milk" is shown in a distinct tint, so it is highlighted. The scenario says "nothing is highlighted". The screen is small and zooming did not enlarge it, so this rests on the colour difference alone.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a one-letter question still searches
Given a few text files, saved and indexed (the footer reads "Up to date") before anything is typed
When the user types "a"
Then the launcher lists results with their scores, and nothing is highlighted
```

**Test data**

- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a deposit equal to thre…” into “Contents”
- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Remember to water the plants and call t…” into “Contents”
- typed “Documents/shopping.txt” into “Path in the home folder, such as Docume…”
- typed “Shopping list: apples, bread, milk, cof…” into “Contents”
- typed “a” into “Search files by meaning”
- ~/Documents/lease.txt: "The tenant pays a deposit equal to three months of rent, 36,000 kr in total."
- ~/Documents/notes.txt: "Remember to water the plants and call the plumber about the kitchen sink."
- ~/Documents/shopping.txt: "Shopping list: apples, bread, milk, coffee and a bag of rice."

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The tenant pays a deposit equal to thre…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The tenant pays a deposit equal to thre…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Remember to water the plants and call t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Remember to water the plants and call t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 1.5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 1.5 s">

9. after: type “Documents/shopping.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/shopping.txt” into “Path in the home folder, such as Docume…”">

10. after: type “Shopping list: apples, bread, milk, cof…” into “Contents”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Shopping list: apples, bread, milk, cof…” into “Contents”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 2 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 2 s">

13. after: wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 3 s">

14. 👁 watched, 1.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after type “a” into “Search files by meaning”">

15. 👁 watched, 2.1 s after type “a” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.1 s after type “a” into “Search files by meaning”">

16. 👁 watched, make the window 1600 × 1200<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, make the window 1600 × 1200">

17. after: type “a” into “Search files by meaning”<br>
   <img src="step-17.png" width="800" alt="step 17: after: type “a” into “Search files by meaning”">

**The screen it ended on**, after: press Control+Equal on “Main menu”

<img src="final.png" width="800" alt="a one-letter question still searches: the final screen">
