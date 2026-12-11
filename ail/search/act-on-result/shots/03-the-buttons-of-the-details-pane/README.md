# ActOnResult · the buttons of the details pane

✅ **Holds.** After clicking "Open" on the chosen result lease.txt, the launcher closed and the file was opened: the 'Opened by the app' line lists .../home/Documents/lease.txt. After reopening from the tray, searching "security deposit" again and clicking "Show in Files", the launcher window disappeared within about 2 s. The 'Opened by the app' line then also lists the file's folder .../home/Documents.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the buttons of the details pane
Given a result is chosen
When the user clicks "Open"
Then the file is opened and the launcher closes
When the user searches again and clicks "Show in Files"
Then the file's folder is opened and the launcher closes
```

**Test data**

- typed “deposit” into “Search files by meaning”
- typed “Documents/lease.txt” into “Path in the home folder, such as Docume…”
- typed “The tenant pays a security deposit of t…” into “Contents”
- typed “security deposit” into “Search files by meaning”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as normal” into “How it starts: as normal, without the m…”
- a text file ~/Documents/lease.txt reading "The tenant pays a security deposit of two months' rent, refunded when the lease ends."

**Steps** (29)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “deposit” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “deposit” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/lease.txt” into “Path in the home folder, such as Docume…”">

5. after: type “The tenant pays a security deposit of t…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The tenant pays a security deposit of t…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “security deposit” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “security deposit” into “Search files by meaning”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 8 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 8 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: wait 20 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 20 s">

12. after: wait 30 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 30 s">

13. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-13.png" width="512" alt="step 13: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

14. after: type “as normal” into “How it starts: as normal, without the m…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “as normal” into “How it starts: as normal, without the m…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 5 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 5 s">

17. after: click “Tray icon”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Tray icon”">

18. after: type “security deposit” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “security deposit” into “Search files by meaning”">

19. 👁 watched, 1 s after click “Open”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1 s after click “Open”">

20. 👁 watched, 2.1 s after click “Open”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Open”">

21. 👁 watched, click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, click “Tray icon”">

22. after: click “Open”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Open”">

23. after: type “security deposit” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: after: type “security deposit” into “Search files by meaning”">

24. 👁 watched, 1.1 s after click “Show in Files”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after click “Show in Files”">

25. 👁 watched, 2.1 s after click “Show in Files”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 2.1 s after click “Show in Files”">

26. 👁 watched, 3 s after click “Show in Files”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 3 s after click “Show in Files”">

27. 👁 watched, 4 s after click “Show in Files”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 4 s after click “Show in Files”">

28. 👁 watched, 5 s after click “Show in Files”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 5 s after click “Show in Files”">

29. 👁 watched, 6 s after click “Show in Files”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 6 s after click “Show in Files”">

**The screen it ended on**, after: click “Show in Files”

<img src="final.png" width="512" alt="the buttons of the details pane: the final screen">
