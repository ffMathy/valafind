# Pacing · pausing from the launcher's menu holds new files back until the user resumes

✅ **Holds.** After "Pause indexing" the banner read "Indexing paused — … of your files are searchable" with a "Resume" button, and the index panel's state read "Paused by you". While paused, searching "apple orchard" did not list held-k7q2.txt over the half-minute watch. After pressing Resume, clearing the search box and seeing the footer read "Up to date", searching "apple orchard" now lists held-k7q2.txt (~/Paused/k7q2, match 0.80).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pausing from the launcher's menu holds new files back until the user resumes
Given the user chose "Pause indexing" in the launcher's menu
Then a banner reads "Indexing paused — … of your files are searchable" with a "Resume" button
And the index panel's state reads "Paused by you"
When the user saves "Paused/<id>/held-<id>.txt" about an orchard of apple trees
Then searching for it does not list "held-<id>.txt", even after half a minute
When the user presses "Resume", clears the search box (while a question stands there, indexing holds back) and
waits until the footer reads "Up to date"
Then searching for "apple orchard" lists "held-<id>.txt"
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- typed “Paused/k7q2/held-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes from the orchard: forty apple tre…” into “Contents”
- typed “apple orchard” into “Search files by meaning”
- indexing paused from the launcher's main menu
- a text file ~/Paused/k7q2/held-k7q2.txt saved while paused, about an apple orchard

**Steps** (33)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: click “Main menu”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Main menu”">

3. before: press Enter on “Main menu”<br>
   <img src="step-03.png" width="320" alt="step 3: before: press Enter on “Main menu”">

4. before: click “Pause indexing”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Pause indexing”">

5. before: wait 1 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 1 s">

6. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

7. before: click “Tap”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Tap”">

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: click “Main menu”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Main menu”">

10. before: click “Pause indexing”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Pause indexing”">

11. before: click “Pause indexing”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Pause indexing”">

12. before: type “Paused/k7q2/held-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “Paused/k7q2/held-k7q2.txt” into “Path in the home folder, such as Docume…”">

13. before: type “Notes from the orchard: forty apple tre…” into “Contents”<br>
   <img src="step-13.png" width="320" alt="step 13: before: type “Notes from the orchard: forty apple tre…” into “Contents”">

14. before: click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Run tool”">

15. before: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “apple orchard” into “Search files by meaning”">

16. before: wait 0.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 0.5 s">

17. 👁 watched, 5 s after wait 0.5 s<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 5 s after wait 0.5 s">

18. 👁 watched, wait 0.5 s<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, wait 0.5 s">

19. 👁 watched, 5.5 s after wait 0.5 s<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 5.5 s after wait 0.5 s">

20. before: wait 0.5 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 0.5 s">

21. 👁 watched, wait 0.5 s<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, wait 0.5 s">

22. 👁 watched, 5 s after wait 0.5 s<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 5 s after wait 0.5 s">

23. 👁 watched, click “Resume”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, click “Resume”">

24. before: wait 1.5 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 1.5 s">

25. before: type “” into “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: before: type “” into “Search files by meaning”">

26. before: press Control+a on “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: before: press Control+a on “Search files by meaning”">

27. before: press Backspace on “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: before: press Backspace on “Search files by meaning”">

28. before: type “” into “Search files by meaning”<br>
   <img src="step-28.png" width="320" alt="step 28: before: type “” into “Search files by meaning”">

29. before: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-29.png" width="320" alt="step 29: before: type “apple orchard” into “Search files by meaning”">

30. 👁 watched, 1 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 1 s after type “apple orchard” into “Search files by meaning”">

31. 👁 watched, 2 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 2 s after type “apple orchard” into “Search files by meaning”">

32. 👁 watched, 3 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 3 s after type “apple orchard” into “Search files by meaning”">

33. 👁 watched, 4 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 4 s after type “apple orchard” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="pausing from the launcher's menu holds new files back until the user resumes: the final screen">
