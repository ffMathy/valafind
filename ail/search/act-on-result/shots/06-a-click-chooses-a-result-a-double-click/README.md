# ActOnResult · a click chooses a result, a double click opens it

❌ **Does not hold.** not decided after 30 actions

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

- typed “notes” into “Search files by meaning”
- chose “Save a text file” in “Tool to run”
- typed “Documents/garden1.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on growing tomatoes in the vegeta…” into “Contents”
- typed “Documents/garden2.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/garden3.txt” into “Path in the home folder, such as Docume…”
- typed “tomato garden” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- chose “List the home folder” in “Tool to run”

**Steps** (28)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notes” into “Search files by meaning”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “Documents/garden1.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/garden1.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Notes on growing tomatoes in the vegeta…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Notes on growing tomatoes in the vegeta…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/garden2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/garden2.txt” into “Path in the home folder, such as Docume…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. after: type “Documents/garden3.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Documents/garden3.txt” into “Path in the home folder, such as Docume…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 1.5 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 1.5 s">

13. after: type “tomato garden” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “tomato garden” into “Search files by meaning”">

14. after: wait 5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 5 s">

15. after: wait 8 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 8 s">

16. after: wait 10 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 10 s">

17. after: wait 15 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 15 s">

18. after: wait 20 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 20 s">

19. after: wait 20 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 20 s">

20. after: wait 30 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 30 s">

21. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-21.png" width="512" alt="step 21: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. after: wait 5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 5 s">

24. after: click “Tray icon”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Tray icon”">

25. after: wait 3 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 3 s">

26. after: wait 3 s<br>
   <img src="step-26.png" width="512" alt="step 26: after: wait 3 s">

27. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-27.png" width="512" alt="step 27: after: choose “List the home folder” in “Tool to run”">

28. after: click “Run tool”<br>
   <img src="step-28.png" width="512" alt="step 28: after: click “Run tool”">

**The screen it ended on**, after: choose “Save a text file” in “Tool to run”

<img src="final.png" width="512" alt="a click chooses a result, a double click opens it: the final screen">
