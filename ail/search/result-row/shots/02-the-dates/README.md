# ResultRow · the dates

✅ **Holds.** The rows read "~/Documents/Datetest · Today 09:12" (lighthouse_today.txt), "~/Documents/Datetest · Yesterday" (lighthouse_yesterday.txt) and "~/Documents/Datetest · 3 Mar 2020" (lighthouse_2020.txt), matching "Today 09:12", "Yesterday" and "3 Mar 2020".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- typed “Documents/Datetest/lighthouse_today.txt” into “Path in the home folder, such as Docume…”
- typed “The lighthouse keeper's logbook: lamp l…” into “Contents”
- typed “Documents/Datetest/lighthouse_yesterday…” into “Path in the home folder, such as Docume…”
- typed “Documents/Datetest/lighthouse_2020.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Datetest/lighthouse_today.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/Datetest/lighthouse_yesterday…” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/Datetest/lighthouse_2020.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “lighthouse keeper logbook” into “Search files by meaning”
- ~/Documents/Datetest/lighthouse_today.txt, changed today at 09:12
- ~/Documents/Datetest/lighthouse_yesterday.txt, changed yesterday at 14:00
- ~/Documents/Datetest/lighthouse_2020.txt, changed 2020-03-03 10:00

**Steps** (23)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/Datetest/lighthouse_today.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/Datetest/lighthouse_today.txt” into “Path in the home folder, such as Docume…”">

2. before: type “The lighthouse keeper's logbook: lamp l…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “The lighthouse keeper's logbook: lamp l…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “Documents/Datetest/lighthouse_yesterday…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “Documents/Datetest/lighthouse_yesterday…” into “Path in the home folder, such as Docume…”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 1 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 1 s">

7. before: type “Documents/Datetest/lighthouse_2020.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Documents/Datetest/lighthouse_2020.txt” into “Path in the home folder, such as Docume…”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-09.png" width="320" alt="step 9: before: choose “Change a file's date” in “Tool to run”">

10. before: type “Documents/Datetest/lighthouse_today.txt” into “Path in the home folder”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Documents/Datetest/lighthouse_today.txt” into “Path in the home folder”">

11. before: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

12. before: click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Run tool”">

13. before: wait 1 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 1 s">

14. before: type “Documents/Datetest/lighthouse_yesterday…” into “Path in the home folder”<br>
   <img src="step-14.png" width="320" alt="step 14: before: type “Documents/Datetest/lighthouse_yesterday…” into “Path in the home folder”">

15. before: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-15.png" width="320" alt="step 15: before: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

16. before: click “Run tool”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Run tool”">

17. before: wait 1 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 1 s">

18. before: type “Documents/Datetest/lighthouse_2020.txt” into “Path in the home folder”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “Documents/Datetest/lighthouse_2020.txt” into “Path in the home folder”">

19. before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

20. before: click “Run tool”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Run tool”">

21. before: wait 1 s<br>
   <img src="step-21.png" width="320" alt="step 21: before: wait 1 s">

22. before: type “lighthouse keeper logbook” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: before: type “lighthouse keeper logbook” into “Search files by meaning”">

23. before: wait 2 s<br>
   <img src="step-23.png" width="320" alt="step 23: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the dates: the final screen">
