# ResultRow · the dates

✅ **Holds.** The three result rows read "~/Documents · Today 09:12" (lighthouse_today.txt), "~/Documents · Yesterday" (lighthouse_yesterday.txt) and "~/Documents · 3 Mar 2020" (lighthouse_2020.txt), as the scenario says.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- typed “Documents/lighthouse_today.txt” into “Path in the home folder, such as Docume…”
- typed “Lighthouse maintenance log: the lamp wa…” into “Contents”
- typed “Documents/lighthouse_yesterday.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/lighthouse_2020.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/lighthouse_today.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/lighthouse_yesterday.txt” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/lighthouse_2020.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “lighthouse maintenance log” into “Search files by meaning”
- ~/Documents/lighthouse_today.txt, changed today at 09:12
- ~/Documents/lighthouse_yesterday.txt, changed yesterday at 14:00
- ~/Documents/lighthouse_2020.txt, changed 2020-03-03 10:00
- each holds "Lighthouse maintenance log: the lamp was cleaned and the lens polished this morning."

**Steps** (24)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lighthouse_today.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lighthouse_today.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lighthouse maintenance log: the lamp wa…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lighthouse maintenance log: the lamp wa…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/lighthouse_yesterday.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/lighthouse_yesterday.txt” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Run tool”">

7. before: type “Documents/lighthouse_2020.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Documents/lighthouse_2020.txt” into “Path in the home folder, such as Docume…”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: wait 1 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1 s">

10. before: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-10.png" width="320" alt="step 10: before: choose “Change a file's date” in “Tool to run”">

11. before: type “Documents/lighthouse_today.txt” into “Path in the home folder”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “Documents/lighthouse_today.txt” into “Path in the home folder”">

12. before: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

13. before: click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Run tool”">

14. before: wait 1 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1 s">

15. before: type “Documents/lighthouse_yesterday.txt” into “Path in the home folder”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “Documents/lighthouse_yesterday.txt” into “Path in the home folder”">

16. before: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

17. before: click “Run tool”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Run tool”">

18. before: wait 1 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 1 s">

19. before: type “Documents/lighthouse_2020.txt” into “Path in the home folder”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “Documents/lighthouse_2020.txt” into “Path in the home folder”">

20. before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. before: wait 1 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 1 s">

23. before: type “lighthouse maintenance log” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: before: type “lighthouse maintenance log” into “Search files by meaning”">

24. before: wait 2 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the dates: the final screen">
