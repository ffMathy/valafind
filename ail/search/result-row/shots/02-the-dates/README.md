# ResultRow · the dates

✅ **Holds.** Searching 'datetest pelican harbour' shows three rows whose captions read "~/Documents · Today 09:12", "~/Documents · Yesterday" and "~/Documents · 3 Mar 2020", as the scenario states.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- typed “Documents/datetest_today.txt” into “Path in the home folder, such as Docume…”
- typed “datetest pelican harbour today notes ab…” into “Contents”
- typed “Documents/datetest_yesterday.txt” into “Path in the home folder, such as Docume…”
- typed “datetest pelican harbour yesterday note…” into “Contents”
- typed “Documents/datetest_old.txt” into “Path in the home folder, such as Docume…”
- typed “datetest pelican harbour old notes abou…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/datetest_today.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/datetest_yesterday.txt” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/datetest_old.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “datetest pelican harbour” into “Search files by meaning”
- ~/Documents/datetest_today.txt, changed today at 09:12
- ~/Documents/datetest_yesterday.txt, changed yesterday at 14:00
- ~/Documents/datetest_old.txt, changed 2020-03-03 10:00

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/datetest_today.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/datetest_today.txt” into “Path in the home folder, such as Docume…”">

3. after: type “datetest pelican harbour today notes ab…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “datetest pelican harbour today notes ab…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/datetest_yesterday.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/datetest_yesterday.txt” into “Path in the home folder, such as Docume…”">

6. after: type “datetest pelican harbour yesterday note…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “datetest pelican harbour yesterday note…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/datetest_old.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/datetest_old.txt” into “Path in the home folder, such as Docume…”">

9. after: type “datetest pelican harbour old notes abou…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “datetest pelican harbour old notes abou…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: wait 1 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 1 s">

12. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-12.png" width="512" alt="step 12: after: choose “Change a file's date” in “Tool to run”">

13. after: type “Documents/datetest_today.txt” into “Path in the home folder”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Documents/datetest_today.txt” into “Path in the home folder”">

14. after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: wait 1 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 1 s">

17. after: type “Documents/datetest_yesterday.txt” into “Path in the home folder”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “Documents/datetest_yesterday.txt” into “Path in the home folder”">

18. after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

19. after: click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Run tool”">

20. after: wait 1 s<br>
   <img src="step-20.png" width="512" alt="step 20: after: wait 1 s">

21. after: type “Documents/datetest_old.txt” into “Path in the home folder”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “Documents/datetest_old.txt” into “Path in the home folder”">

22. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-22.png" width="512" alt="step 22: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

23. after: click “Run tool”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Run tool”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="the dates: the final screen">
