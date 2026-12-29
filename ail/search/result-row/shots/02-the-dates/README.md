# ResultRow · the dates

✅ **Holds.** The results show tractor_today.txt with "~/Documents · Today 09:12", tractor_yesterday.txt with "~/Documents · Yesterday" and tractor_2020.txt with "~/Documents · 3 Mar 2020", as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/tractor_today.txt” into “Path in the home folder, such as Docume…”
- typed “Tractor repair notes: how to replace th…” into “Contents”
- typed “Documents/tractor_yesterday.txt” into “Path in the home folder, such as Docume…”
- typed “Tractor repair notes: how to fix the cl…” into “Contents”
- typed “Documents/tractor_2020.txt” into “Path in the home folder, such as Docume…”
- typed “Tractor repair notes: how to change the…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/tractor_today.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/tractor_yesterday.txt” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/tractor_2020.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “tractor repair” into “Search files by meaning”
- Documents/tractor_today.txt, a text file of tractor repair notes, dated today 09:12
- Documents/tractor_yesterday.txt, a text file of tractor repair notes, dated yesterday 14:00
- Documents/tractor_2020.txt, a text file of tractor repair notes, dated 2020-03-03 10:00

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/tractor_today.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/tractor_today.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Tractor repair notes: how to replace th…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Tractor repair notes: how to replace th…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/tractor_yesterday.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/tractor_yesterday.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Tractor repair notes: how to fix the cl…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Tractor repair notes: how to fix the cl…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Documents/tractor_2020.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Documents/tractor_2020.txt” into “Path in the home folder, such as Docume…”">

12. after: type “Tractor repair notes: how to change the…” into “Contents”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Tractor repair notes: how to change the…” into “Contents”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: after: choose “Change a file's date” in “Tool to run”">

15. after: type “Documents/tractor_today.txt” into “Path in the home folder”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Documents/tractor_today.txt” into “Path in the home folder”">

16. after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “Documents/tractor_yesterday.txt” into “Path in the home folder”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “Documents/tractor_yesterday.txt” into “Path in the home folder”">

19. after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: type “Documents/tractor_2020.txt” into “Path in the home folder”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “Documents/tractor_2020.txt” into “Path in the home folder”">

22. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

24. after: wait 2 s<br>
   <img src="step-24.png" width="512" alt="step 24: after: wait 2 s">

**The screen it ended on**, after: type “tractor repair” into “Search files by meaning”

<img src="final.png" width="512" alt="the dates: the final screen">
