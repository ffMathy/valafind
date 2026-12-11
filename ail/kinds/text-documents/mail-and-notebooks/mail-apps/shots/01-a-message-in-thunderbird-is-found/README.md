# MailApps · a message in Thunderbird is found

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a message in Thunderbird is found
Given Thunderbird's Inbox holds a message "Dentist appointment" that says "Your teeth cleaning <code> is
booked for Tuesday at nine."
When the user searches for "when do I see the dentist"
Then the Inbox is listed with a passage that holds the code
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”
- typed “From - Tue Dec 08 09:00:00 2026
Subject…” into “Contents”
- typed “when do I see the dentist” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”
- chose “Restart Valafind” in “Tool to run”
- chose “List the home folder” in “Tool to run”

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Save a text file” in “Tool to run”">

4. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”">

5. after: type “From - Tue Dec 08 09:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “From - Tue Dec 08 09:00:00 2026
Subject…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “when do I see the dentist” into “Search files by meaning”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “when do I see the dentist” into “Search files by meaning”">

10. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Show a file of the home folder” in “Tool to run”">

11. after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 1.5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 1.5 s">

14. after: click “Index status and preferences”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Index status and preferences”">

15. after: click “Index status and preferences”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Index status and preferences”">

16. after: click “Cancel”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Cancel”">

17. after: wait 1.5 s<br>
   <img src="step-17.png" width="512" alt="step 17: after: wait 1.5 s">

18. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-18.png" width="512" alt="step 18: after: choose “Restart Valafind” in “Tool to run”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 3 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 3 s">

21. after: click “Tray icon”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Tray icon”">

22. after: wait 3 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 3 s">

23. after: wait 3 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 3 s">

24. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-24.png" width="512" alt="step 24: after: choose “List the home folder” in “Tool to run”">

25. after: click “Run tool”<br>
   <img src="step-25.png" width="512" alt="step 25: after: click “Run tool”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a message in Thunderbird is found: the final screen">
