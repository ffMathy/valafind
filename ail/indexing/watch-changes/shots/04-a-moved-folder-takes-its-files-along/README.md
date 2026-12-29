# WatchChanges · a moved folder takes its files along

✅ **Holds.** After moving the folder Inbox/k7q2/Old to Inbox/k7q2/New and leaving the search box empty for a minute, searching for "desert caravan" shows "1 result": "moved-k7q2.txt" under "~/Inbox/k7q2/New". Nothing is listed under "~/Inbox/k7q2/Old" any more, where it was listed before the move.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a moved folder takes its files along
Given a folder "Inbox/<id>/Old" holding "moved-<id>.txt" about a desert caravan, listed under "~/Inbox/<id>/Old"
When the user moves the folder to "Inbox/<id>/New" and leaves the search box empty for a minute
Then searching for "desert caravan" lists "moved-<id>.txt" under "~/Inbox/<id>/New"
```

**Test data**

- typed “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “The desert caravan crossed the dunes fo…” into “Contents”
- typed “desert caravan” into “Search files by meaning”
- chose “Rename a file” in “Tool to run”
- typed “Inbox/k7q2/Old” into “Path in the home folder”
- typed “Inbox/k7q2/New” into “New path in the home folder”
- a text file Inbox/k7q2/Old/moved-k7q2.txt about a desert caravan crossing the dunes
- the folder Inbox/k7q2/Old, moved to Inbox/k7q2/New

**Steps** (35)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Inbox/k7q2/Old/moved-k7q2.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The desert caravan crossed the dunes fo…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The desert caravan crossed the dunes fo…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 2.1 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2.1 s after type “desert caravan” into “Search files by meaning”">

6. 👁 watched, 4 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 4 s after type “desert caravan” into “Search files by meaning”">

7. 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”">

8. 👁 watched, 8 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 8 s after type “desert caravan” into “Search files by meaning”">

9. 👁 watched, 10 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 10 s after type “desert caravan” into “Search files by meaning”">

10. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “desert caravan” into “Search files by meaning”">

11. after: type “” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “” into “Search files by meaning”">

12. 👁 watched, 1.6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1.6 s after type “desert caravan” into “Search files by meaning”">

13. 👁 watched, 3.1 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3.1 s after type “desert caravan” into “Search files by meaning”">

14. 👁 watched, 4.6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4.6 s after type “desert caravan” into “Search files by meaning”">

15. 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 6 s after type “desert caravan” into “Search files by meaning”">

16. after: type “desert caravan” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “desert caravan” into “Search files by meaning”">

17. after: choose “Rename a file” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “Rename a file” in “Tool to run”">

18. after: type “Inbox/k7q2/Old” into “Path in the home folder”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “Inbox/k7q2/Old” into “Path in the home folder”">

19. after: type “Inbox/k7q2/New” into “New path in the home folder”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “Inbox/k7q2/New” into “New path in the home folder”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. 👁 watched, 1 s after type “” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1 s after type “” into “Search files by meaning”">

22. 👁 watched, 2 s after type “” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2 s after type “” into “Search files by meaning”">

23. 👁 watched, 3 s after type “” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3 s after type “” into “Search files by meaning”">

24. after: type “” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: after: type “” into “Search files by meaning”">

25. after: press Control+a on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press Control+a on “Search files by meaning”">

26. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

27. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

28. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

29. after: press Backspace on “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: after: press Backspace on “Search files by meaning”">

30. after: wait 15 s<br>
   <img src="step-30.png" width="512" alt="step 30: after: wait 15 s">

31. 👁 watched, 1 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1 s after type “desert caravan” into “Search files by meaning”">

32. 👁 watched, 2 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 2 s after type “desert caravan” into “Search files by meaning”">

33. 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 3 s after type “desert caravan” into “Search files by meaning”">

34. 👁 watched, 4 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 4 s after type “desert caravan” into “Search files by meaning”">

35. 👁 watched, 5 s after type “desert caravan” into “Search files by meaning”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 5 s after type “desert caravan” into “Search files by meaning”">

**The screen it ended on**, after: type “desert caravan” into “Search files by meaning”

<img src="final.png" width="512" alt="a moved folder takes its files along: the final screen">
