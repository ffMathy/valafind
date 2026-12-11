# MailApps · Thunderbird's newest message comes first

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Thunderbird's newest message comes first
Given Thunderbird's Inbox holds a message "We should paint the fence green this weekend.", then a newer
message "The chess tournament <code> starts at noon."
When the user searches for "chess competition"
Then the Inbox is listed with a passage that starts "Subject:" and holds the code
```

**Test data**

- typed “.thunderbird/k3v9q2xa.default-release/M…” into “Path in the home folder, such as Docume…”
- typed “From - Sat Dec 05 09:00:00 2026
Subject…” into “Contents”
- typed “chess competition” into “Search files by meaning”
- chose “List folders in Valafind's settings” in “Tool to run”
- typed “.” into “Folders, one per line: paths in the hom…”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/k3v9q2xa.default-release/M…” into “Path in the home folder, such as .confi…”

**Steps** (26)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/k3v9q2xa.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/k3v9q2xa.default-release/M…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Sat Dec 05 09:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Sat Dec 05 09:00:00 2026
Subject…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “chess competition” into “Search files by meaning”">

6. after: wait 4 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 4 s">

7. after: type “chess competition” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “chess competition” into “Search files by meaning”">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: choose “List folders in Valafind's settings” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “List folders in Valafind's settings” in “Tool to run”">

10. after: type “.” into “Folders, one per line: paths in the hom…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “.” into “Folders, one per line: paths in the hom…”">

11. after: click “Run tool”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Run tool”">

12. after: wait 4 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 4 s">

13. after: click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tray icon”">

14. after: wait 2 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 2 s">

15. after: wait 4 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 4 s">

16. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-16.png" width="512" alt="step 16: after: choose “Show a file of the home folder” in “Tool to run”">

17. after: type “.thunderbird/k3v9q2xa.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “.thunderbird/k3v9q2xa.default-release/M…” into “Path in the home folder, such as .confi…”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

19. after: wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 2 s">

20. after: type “” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “” into “Search files by meaning”">

21. after: click “Index status and preferences”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Index status and preferences”">

22. after: click “Main menu”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Main menu”">

23. after: click “Save”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Save”">

24. after: wait 2 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 2 s">

25. after: click “Index status and preferences”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Index status and preferences”">

26. after: choose “List folders in Valafind's settings” in “Tool to run”<br>
   <img src="step-26.png" width="512" alt="step 26: after: choose “List folders in Valafind's settings” in “Tool to run”">

**The screen it ended on**, after: click “Cancel”

<img src="final.png" width="512" alt="Thunderbird's newest message comes first: the final screen">
