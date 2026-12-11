# Pacing · pausing from the launcher's menu holds new files back until the user resumes

✅ **Holds.** While paused, the banner read "Indexing paused" with a "Resume" button and the index panel read "Paused by you". Searching "apple orchard" for 30 s did not list held-q7k3.txt. After pressing Resume, clearing the search box and seeing the footer read "Up to date", searching "apple orchard" now lists "held-q7k3.txt" (~/Paused/q7k3, match 0.79) as the only result.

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

- typed “Paused/q7k3/held-q7k3.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on our orchard of apple trees: we…” into “Contents”
- typed “apple orchard” into “Search files by meaning”
- paused indexing through the launcher's main menu
- a text file ~/Paused/q7k3/held-q7k3.txt about an orchard of Cox and Bramley apple trees, saved while paused

**Steps** (31)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: click “Main menu”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Main menu”">

3. before: click “Pause indexing”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Pause indexing”">

4. before: press Enter on “Main menu”<br>
   <img src="step-04.png" width="320" alt="step 4: before: press Enter on “Main menu”">

5. before: click “Pause indexing”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Pause indexing”">

6. before: click “Tray icon”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Tray icon”">

7. before: wait 1.5 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 1.5 s">

8. before: click “Main menu”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Main menu”">

9. 👁 watched, 0.6 s after click “Main menu”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 0.6 s after click “Main menu”">

10. 👁 watched, 1 s after click “Main menu”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1 s after click “Main menu”">

11. 👁 watched, 1.5 s after click “Main menu”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 1.5 s after click “Main menu”">

12. 👁 watched, click “Pause indexing”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, click “Pause indexing”">

13. before: press Enter on “Pause indexing”<br>
   <img src="step-13.png" width="320" alt="step 13: before: press Enter on “Pause indexing”">

14. before: type “Paused/q7k3/held-q7k3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “Paused/q7k3/held-q7k3.txt” into “Path in the home folder, such as Docume…”">

15. before: type “Notes on our orchard of apple trees: we…” into “Contents”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “Notes on our orchard of apple trees: we…” into “Contents”">

16. before: click “Run tool”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Run tool”">

17. before: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “apple orchard” into “Search files by meaning”">

18. before: wait 30 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 30 s">

19. before: click “Resume”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Resume”">

20. before: click “Resume”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Resume”">

21. before: type “” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: before: type “” into “Search files by meaning”">

22. before: press Control+a on “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: before: press Control+a on “Search files by meaning”">

23. before: press Backspace on “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: press Backspace on “Search files by meaning”">

24. 👁 watched, 1.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 1.5 s after press Backspace on “Search files by meaning”">

25. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

26. 👁 watched, 4.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 4.5 s after press Backspace on “Search files by meaning”">

27. 👁 watched, type “apple orchard” into “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, type “apple orchard” into “Search files by meaning”">

28. 👁 watched, 1 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 1 s after type “apple orchard” into “Search files by meaning”">

29. 👁 watched, 2 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 2 s after type “apple orchard” into “Search files by meaning”">

30. 👁 watched, 3 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 3 s after type “apple orchard” into “Search files by meaning”">

31. 👁 watched, 4 s after type “apple orchard” into “Search files by meaning”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 4 s after type “apple orchard” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="pausing from the launcher's menu holds new files back until the user resumes: the final screen">
