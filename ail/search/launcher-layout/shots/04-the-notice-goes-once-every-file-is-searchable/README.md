# LauncherLayout · the notice goes once every file is searchable

✅ **Holds.** After making 10 new notes in ~/Notes, searching while they were indexed, clearing the box and waiting, the second search for "notes about the workshop" shows its 10 results with no yellow "Indexing isn’t finished yet…" notice under the header. The footer shows the green tick and "Up to date" at the left.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the notice goes once every file is searchable
Given a handful of new files (such as 10 notes) are being indexed, and the notice is shown over the results of a
question
When the user clears the question, indexing finishes (while a question stands in the box it holds back), and
the user asks again
Then the notice is gone, and the footer reads "✓ Up to date"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “10” into “How many, such as 200”
- typed “notes about the workshop” into “Search files by meaning”
- 10 text notes (note-1.txt … note-10.txt) saved in ~/Notes with the desktop tool, so they were being indexed while the first question was asked

**Steps** (27)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “10” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “10” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “notes about the workshop” into “Search files by meaning”">

6. 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”">

7. 👁 watched, 1.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.1 s after type “notes about the workshop” into “Search files by meaning”">

8. 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”">

9. 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”">

10. 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”">

11. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, type “” into “Search files by meaning”">

12. 👁 watched, 1 s after type “” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 1 s after type “” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 2.1 s after type “” into “Search files by meaning”">

14. 👁 watched, 3 s after type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 3 s after type “” into “Search files by meaning”">

15. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, press Control+a on “Search files by meaning”">

16. before: press Backspace on “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: press Backspace on “Search files by meaning”">

17. 👁 watched, 1.6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 1.6 s after press Backspace on “Search files by meaning”">

18. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

19. 👁 watched, 4.5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 4.5 s after press Backspace on “Search files by meaning”">

20. 👁 watched, wait 1 s<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, wait 1 s">

21. 👁 watched, 2.5 s after wait 1 s<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 2.5 s after wait 1 s">

22. 👁 watched, 5.1 s after wait 1 s<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 5.1 s after wait 1 s">

23. 👁 watched, 7.5 s after wait 1 s<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 7.5 s after wait 1 s">

24. 👁 watched, type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, type “notes about the workshop” into “Search files by meaning”">

25. 👁 watched, 1.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 1.1 s after type “notes about the workshop” into “Search files by meaning”">

26. 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”">

27. 👁 watched, 3.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 3.1 s after type “notes about the workshop” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="the notice goes once every file is searchable: the final screen">
