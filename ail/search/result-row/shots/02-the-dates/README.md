# ResultRow · the dates

✅ **Holds.** The three result rows read "~/Documents/Dates · Today 09:12" (today_heron.txt), "~/Documents/Dates · Yesterday" (yesterday_heron.txt) and "~/Documents/Dates · 3 Mar 2020" (old_heron.txt), matching the scenario's three dates.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- typed “Documents/Dates/today_heron.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about grey herons standing by the…” into “Contents”
- typed “Documents/Dates/yesterday_heron.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/Dates/old_heron.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Dates/today_heron.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/Dates/yesterday_heron.txt” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/Dates/old_heron.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “notes about grey herons by the lake” into “Search files by meaning”
- three text files about grey herons in ~/Documents/Dates: today_heron.txt dated today 09:12, yesterday_heron.txt dated yesterday 14:00, old_heron.txt dated 2020-03-03 10:00

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Dates/today_heron.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Dates/today_heron.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes about grey herons standing by the…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes about grey herons standing by the…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/Dates/yesterday_heron.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/Dates/yesterday_heron.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/Dates/old_heron.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/Dates/old_heron.txt” into “Path in the home folder, such as Docume…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-09.png" width="512" alt="step 9: after: choose “Change a file's date” in “Tool to run”">

10. after: type “Documents/Dates/today_heron.txt” into “Path in the home folder”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Documents/Dates/today_heron.txt” into “Path in the home folder”">

11. after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: type “Documents/Dates/yesterday_heron.txt” into “Path in the home folder”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Documents/Dates/yesterday_heron.txt” into “Path in the home folder”">

14. after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

15. after: click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Run tool”">

16. after: type “Documents/Dates/old_heron.txt” into “Path in the home folder”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “Documents/Dates/old_heron.txt” into “Path in the home folder”">

17. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

18. after: click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Run tool”">

**The screen it ended on**, after: type “notes about grey herons by the lake” into “Search files by meaning”

<img src="final.png" width="512" alt="the dates: the final screen">
