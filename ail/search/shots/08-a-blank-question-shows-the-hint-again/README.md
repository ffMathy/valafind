# SearchFiles · a blank question shows the hint again

✅ **Holds.** Before deleting, the launcher showed the result notes.txt under "Best matches by meaning" with score 0.69 ("1 result · 1 ms"). After select-all and Backspace, the box is empty and the result row is gone. The hint "Search your files by meaning" is shown with its description, and it stayed for the 3 s watched.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a blank question shows the hint again
Given results are shown
When the user deletes the question, or types only spaces
Then the results go and "Search your files by meaning" is shown
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we discussed the garden …” into “Contents”
- typed “garden tomatoes” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- chose “Run Valafind from a terminal” in “Tool to run”
- a text file ~/Documents/notes.txt: "Meeting notes: we discussed the garden project and planted tomatoes in spring.", searched as "garden tomatoes"

**Steps** (36)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notes” into “Search files by meaning”">

3. after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/notes.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Meeting notes: we discussed the garden …” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Meeting notes: we discussed the garden …” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “garden tomatoes” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “garden tomatoes” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 8 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 8 s">

9. after: wait 10 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 10 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 20 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 20 s">

12. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 10 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 10 s">

15. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-15.png" width="512" alt="step 15: after: choose “Run Valafind from a terminal” in “Tool to run”">

16. after: wait 5 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 5 s">

17. after: type “garden tomatoes” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “garden tomatoes” into “Search files by meaning”">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

19. 👁 watched, 0.5 s after type “” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 0.5 s after type “” into “Search files by meaning”">

20. 👁 watched, 1.1 s after type “” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 1.1 s after type “” into “Search files by meaning”">

21. 👁 watched, 1.6 s after type “” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.6 s after type “” into “Search files by meaning”">

22. 👁 watched, press Backspace on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, press Backspace on “Search files by meaning”">

23. 👁 watched, 1.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.1 s after press Backspace on “Search files by meaning”">

24. 👁 watched, 2.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.1 s after press Backspace on “Search files by meaning”">

25. 👁 watched, type “garden tomatoes” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, type “garden tomatoes” into “Search files by meaning”">

26. 👁 watched, 1 s after type “garden tomatoes” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1 s after type “garden tomatoes” into “Search files by meaning”">

27. 👁 watched, 2 s after type “garden tomatoes” into “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after type “garden tomatoes” into “Search files by meaning”">

28. 👁 watched, 3 s after type “garden tomatoes” into “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 3 s after type “garden tomatoes” into “Search files by meaning”">

29. after: type “” into “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: after: type “” into “Search files by meaning”">

30. after: press Control+a on “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: after: press Control+a on “Search files by meaning”">

31. 👁 watched, 0.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 0.6 s after press Backspace on “Search files by meaning”">

32. 👁 watched, 1.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.1 s after press Backspace on “Search files by meaning”">

33. 👁 watched, 1.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.6 s after press Backspace on “Search files by meaning”">

34. 👁 watched, 2.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 2.1 s after press Backspace on “Search files by meaning”">

35. 👁 watched, 2.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 2.5 s after press Backspace on “Search files by meaning”">

36. 👁 watched, 3.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 3.1 s after press Backspace on “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
