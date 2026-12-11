# ResultRow · the dates

✅ **Holds.** The search 'kayak rental receipt' returns three rows. Their captions read "~/Documents · Today 09:12" (kayak_rental_today.txt), "~/Documents · Yesterday" (kayak_rental_yesterday.txt) and "~/Documents · 3 Mar 2020" (kayak_rental_2020.txt).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the dates
Given files changed today at 09:12, yesterday, and on 3 March 2020
Then their rows read "Today 09:12", "Yesterday" and "3 Mar 2020"
```

**Test data**

- typed “Documents/kayak_rental_today.txt” into “Path in the home folder, such as Docume…”
- typed “Kayak rental receipt: two kayaks rented…” into “Contents”
- typed “Documents/kayak_rental_yesterday.txt” into “Path in the home folder, such as Docume…”
- typed “Documents/kayak_rental_2020.txt” into “Path in the home folder, such as Docume…”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/kayak_rental_today.txt” into “Path in the home folder”
- typed “today 09:12” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/kayak_rental_yesterday.txt” into “Path in the home folder”
- typed “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “Documents/kayak_rental_2020.txt” into “Path in the home folder”
- typed “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”
- typed “kayak rental receipt” into “Search files by meaning”
- three text files in ~/Documents about a kayak rental receipt: kayak_rental_today.txt changed today at 09:12, kayak_rental_yesterday.txt changed yesterday at 14:00, kayak_rental_2020.txt changed on 2020-03-03 at 10:00

**Steps** (22)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/kayak_rental_today.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/kayak_rental_today.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Kayak rental receipt: two kayaks rented…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Kayak rental receipt: two kayaks rented…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/kayak_rental_yesterday.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/kayak_rental_yesterday.txt” into “Path in the home folder, such as Docume…”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: type “Documents/kayak_rental_2020.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/kayak_rental_2020.txt” into “Path in the home folder, such as Docume…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-10.png" width="512" alt="step 10: after: choose “Change a file's date” in “Tool to run”">

11. after: type “Documents/kayak_rental_today.txt” into “Path in the home folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Documents/kayak_rental_today.txt” into “Path in the home folder”">

12. after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “today 09:12” into “Date and time, such as 2020-03-03 10:00…”">

13. after: click “Run tool”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Run tool”">

14. after: wait 1.5 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 1.5 s">

15. after: type “Documents/kayak_rental_yesterday.txt” into “Path in the home folder”<br>
   <img src="step-15.png" width="512" alt="step 15: after: type “Documents/kayak_rental_yesterday.txt” into “Path in the home folder”">

16. after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “yesterday 14:00” into “Date and time, such as 2020-03-03 10:00…”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1.5 s">

19. after: type “Documents/kayak_rental_2020.txt” into “Path in the home folder”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “Documents/kayak_rental_2020.txt” into “Path in the home folder”">

20. after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “2020-03-03 10:00” into “Date and time, such as 2020-03-03 10:00…”">

21. after: click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Run tool”">

22. after: wait 1.5 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 1.5 s">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="the dates: the final screen">
