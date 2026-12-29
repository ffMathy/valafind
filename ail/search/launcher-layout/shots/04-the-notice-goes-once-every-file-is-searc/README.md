# LauncherLayout · the notice goes once every file is searchable

✅ **Holds.** While the 10 new notes were being indexed, the yellow notice showed over the results of "notes" (66% searchable). After the box was cleared and indexing finished, asking "notes" again shows "10 results" with no yellow notice between the header and "Best matches by meaning", and the footer reads "✓ Up to date".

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
- typed “notes” into “Search files by meaning”
- 10 text notes (note-1.txt to note-10.txt) saved in ~/Notes with the desktop tool "Save many text files"
- the question "notes", asked once during indexing and again after it finished

**Steps** (32)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “10” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “10” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 0.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after type “notes” into “Search files by meaning”">

7. 👁 watched, 1.1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after type “notes” into “Search files by meaning”">

8. 👁 watched, 1.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after type “notes” into “Search files by meaning”">

9. 👁 watched, 2.1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after type “notes” into “Search files by meaning”">

10. 👁 watched, 2.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after type “notes” into “Search files by meaning”">

11. 👁 watched, 3 s after type “notes” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after type “notes” into “Search files by meaning”">

12. after: type “notes” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes” into “Search files by meaning”">

13. 👁 watched, 2 s after type “” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 2 s after type “” into “Search files by meaning”">

14. 👁 watched, 4 s after type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4 s after type “” into “Search files by meaning”">

15. 👁 watched, 6 s after type “” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 6 s after type “” into “Search files by meaning”">

16. 👁 watched, 8 s after type “” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 8 s after type “” into “Search files by meaning”">

17. 👁 watched, 10 s after type “” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 10 s after type “” into “Search files by meaning”">

18. after: type “” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “” into “Search files by meaning”">

19. after: press Control+a on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press Control+a on “Search files by meaning”">

20. 👁 watched, 2.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after press Backspace on “Search files by meaning”">

21. 👁 watched, 4 s after press Backspace on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 4 s after press Backspace on “Search files by meaning”">

22. 👁 watched, 6.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 6.1 s after press Backspace on “Search files by meaning”">

23. 👁 watched, 8.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 8.1 s after press Backspace on “Search files by meaning”">

24. 👁 watched, 10.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 10.1 s after press Backspace on “Search files by meaning”">

25. after: press Backspace on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: after: press Backspace on “Search files by meaning”">

26. after: wait 6 s<br>
   <img src="step-26.png" width="512" alt="step 26: after: wait 6 s">

27. 👁 watched, 0.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 0.5 s after type “notes” into “Search files by meaning”">

28. 👁 watched, 1 s after type “notes” into “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 1 s after type “notes” into “Search files by meaning”">

29. 👁 watched, 1.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.5 s after type “notes” into “Search files by meaning”">

30. 👁 watched, 2 s after type “notes” into “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 2 s after type “notes” into “Search files by meaning”">

31. 👁 watched, 2.5 s after type “notes” into “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.5 s after type “notes” into “Search files by meaning”">

32. 👁 watched, 3 s after type “notes” into “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 3 s after type “notes” into “Search files by meaning”">

**The screen it ended on**, after: type “notes” into “Search files by meaning”

<img src="final.png" width="512" alt="the notice goes once every file is searchable: the final screen">
