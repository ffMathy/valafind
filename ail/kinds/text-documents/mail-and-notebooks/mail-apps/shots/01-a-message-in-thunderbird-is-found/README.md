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

- typed “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”
- typed “From - Tue Dec 08 09:00:00 2026
X-Mozil…” into “Contents”
- typed “when do I see the dentist” into “Search files by meaning”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”
- chose “Save a text file” in “Tool to run”
- chose “List folders in Valafind's settings” in “Tool to run”

**Steps** (33)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”">

3. after: type “From - Tue Dec 08 09:00:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “From - Tue Dec 08 09:00:00 2026
X-Mozil…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. 👁 watched, 1.6 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1.6 s after type “when do I see the dentist” into “Search files by meaning”">

6. 👁 watched, 3.1 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after type “when do I see the dentist” into “Search files by meaning”">

7. 👁 watched, 4.6 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4.6 s after type “when do I see the dentist” into “Search files by meaning”">

8. 👁 watched, type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, type “when do I see the dentist” into “Search files by meaning”">

9. 👁 watched, 1 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after type “when do I see the dentist” into “Search files by meaning”">

10. 👁 watched, 2 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2 s after type “when do I see the dentist” into “Search files by meaning”">

11. 👁 watched, 3 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after type “when do I see the dentist” into “Search files by meaning”">

12. 👁 watched, choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, choose “Show a file of the home folder” in “Tool to run”">

13. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “when do I see the dentist” into “Search files by meaning”">

14. after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as .confi…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 1.5 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 1.5 s">

17. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-17.png" width="512" alt="step 17: after: choose “Save a text file” in “Tool to run”">

18. after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “.thunderbird/k3x9q2.default-release/Mai…” into “Path in the home folder, such as Docume…”">

19. after: type “From - Tue Dec 08 09:00:00 2026
X-Mozil…” into “Contents”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “From - Tue Dec 08 09:00:00 2026
X-Mozil…” into “Contents”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: type “” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “” into “Search files by meaning”">

22. after: click “Index status and preferences”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Index status and preferences”">

23. after: choose “List folders in Valafind's settings” in “Tool to run”<br>
   <img src="step-23.png" width="512" alt="step 23: after: choose “List folders in Valafind's settings” in “Tool to run”">

24. after: click “Cancel”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Cancel”">

25. after: wait 1.5 s<br>
   <img src="step-25.png" width="512" alt="step 25: after: wait 1.5 s">

26. 👁 watched, 0.8 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 0.8 s after type “when do I see the dentist” into “Search files by meaning”">

27. 👁 watched, 1.5 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after type “when do I see the dentist” into “Search files by meaning”">

28. 👁 watched, 2.3 s after type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.3 s after type “when do I see the dentist” into “Search files by meaning”">

29. 👁 watched, click “Main menu”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, click “Main menu”">

30. after: type “when do I see the dentist” into “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: after: type “when do I see the dentist” into “Search files by meaning”">

31. after: click “Cancel”<br>
   <img src="step-31.png" width="512" alt="step 31: after: click “Cancel”">

32. after: click “Cancel”<br>
   <img src="step-32.png" width="512" alt="step 32: after: click “Cancel”">

33. after: wait 1.5 s<br>
   <img src="step-33.png" width="512" alt="step 33: after: wait 1.5 s">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="a message in Thunderbird is found: the final screen">
