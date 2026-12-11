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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a long text file” in “Tool to run”">

2. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-02.png" width="320" alt="step 2: before: choose “Save a text file” in “Tool to run”">

3. before: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as Docume…”">

4. before: type “From - Tue Dec 08 09:00:00 2026
Subject…” into “Contents”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “From - Tue Dec 08 09:00:00 2026
Subject…” into “Contents”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “when do I see the dentist” into “Search files by meaning”">

7. before: wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: before: wait 3 s">

8. before: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “when do I see the dentist” into “Search files by meaning”">

9. before: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-09.png" width="320" alt="step 9: before: choose “Show a file of the home folder” in “Tool to run”">

10. before: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “.thunderbird/abcd1234.default-release/M…” into “Path in the home folder, such as .confi…”">

11. before: click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Run tool”">

12. before: wait 1.5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 1.5 s">

13. before: click “Index status and preferences”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Index status and preferences”">

14. before: click “Index status and preferences”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Index status and preferences”">

15. before: click “Cancel”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Cancel”">

16. before: wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1.5 s">

17. before: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-17.png" width="320" alt="step 17: before: choose “Restart Valafind” in “Tool to run”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: wait 3 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 3 s">

20. before: click “Tray icon”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Tray icon”">

21. before: wait 3 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 3 s">

22. before: wait 3 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 3 s">

23. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-23.png" width="320" alt="step 23: before: choose “List the home folder” in “Tool to run”">

24. before: click “Run tool”<br>
   <img src="step-24.png" width="320" alt="step 24: before: click “Run tool”">

25. before: wait 1.5 s<br>
   <img src="step-25.png" width="320" alt="step 25: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a message in Thunderbird is found: the final screen">
