# ResultRow · the dates

✅ **Holds.** The three rows read "~/Documents/datetest · Today 09:12" (morning_bakery.txt), "~/Documents/datetest · Yesterday" (garden_shed.txt) and "~/Documents/datetest · 3 Mar 2020" (old_tractor.txt).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- typed “Documents/datetest/morning_bakery.txt” into “Path in the home folder, such as Docume…”
- typed “The morning bakery opens at six and sel…” into “Contents”
- typed “Documents/datetest/garden_shed.txt” into “Path in the home folder, such as Docume…”
- typed “The garden shed holds the lawn mower, t…” into “Contents”
- typed “Documents/datetest/old_tractor.txt” into “Path in the home folder, such as Docume…”
- typed “The old tractor in the barn needs a new…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/datetest/morning_bakery.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/datetest/garden_shed.txt” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/datetest/old_tractor.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “bakery garden shed old tractor” into “Search files by meaning”
- ~/Documents/datetest/morning_bakery.txt, changed today at 09:12
- ~/Documents/datetest/garden_shed.txt, changed yesterday at 14:00
- ~/Documents/datetest/old_tractor.txt, changed 2020-03-03 10:00

**Steps** (21)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/datetest/morning_bakery.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/datetest/morning_bakery.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The morning bakery opens at six and sel…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The morning bakery opens at six and sel…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/datetest/garden_shed.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/datetest/garden_shed.txt” into “Path in the home folder, such as Docume…”">

6. after: type “The garden shed holds the lawn mower, t…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “The garden shed holds the lawn mower, t…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/datetest/old_tractor.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/datetest/old_tractor.txt” into “Path in the home folder, such as Docume…”">

9. after: type “The old tractor in the barn needs a new…” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “The old tractor in the barn needs a new…” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Change a file's date” in “Tool to run”">

12. after: type “Documents/datetest/morning_bakery.txt” into “Path in the home folder”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Documents/datetest/morning_bakery.txt” into “Path in the home folder”">

13. after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: type “Documents/datetest/garden_shed.txt” into “Path in the home folder”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Documents/datetest/garden_shed.txt” into “Path in the home folder”">

16. after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: type “Documents/datetest/old_tractor.txt” into “Path in the home folder”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “Documents/datetest/old_tractor.txt” into “Path in the home folder”">

19. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

20. after: click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Run tool”">

21. after: type “bakery garden shed old tractor” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: type “bakery garden shed old tractor” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="the dates: the final screen">
