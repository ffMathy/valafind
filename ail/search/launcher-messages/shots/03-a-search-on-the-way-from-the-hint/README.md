# LauncherMessages · a search on the way from the hint

✅ **Holds.** With 5 notes indexed and the hint shown ("Search your files by meaning"), typing "notes about the garden" changed the hint's title to "Searching…" (watched screens 13 to 15) while no results were shown yet; it stayed until the results came, and the list now shows 5 results ("5 results · 383 ms").

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search on the way from the hint
Given a few files are indexed, so a search reads the question with the model and takes a moment
And the hint is shown
When the user types and the first search has not answered yet
Then the hint's title reads "Searching…" until the results come
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “5” into “How many, such as 200”
- typed “notes about the garden” into “Search files by meaning”
- 5 text notes, note-1.txt to note-5.txt, saved in ~/Notes and indexed ("Up to date")

**Steps** (25)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “5” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “5” into “How many, such as 200”">

5. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Run tool”">

6. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 2 s after click “Run tool”">

7. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 3.1 s after click “Run tool”">

8. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 4.1 s after click “Run tool”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. 👁 watched, 0.2 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.2 s after type “notes about the garden” into “Search files by meaning”">

12. 👁 watched, 0.5 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.5 s after type “notes about the garden” into “Search files by meaning”">

13. 👁 watched, 0.7 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.7 s after type “notes about the garden” into “Search files by meaning”">

14. 👁 watched, 0.9 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 0.9 s after type “notes about the garden” into “Search files by meaning”">

15. 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1 s after type “notes about the garden” into “Search files by meaning”">

16. 👁 watched, 1.2 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.2 s after type “notes about the garden” into “Search files by meaning”">

17. 👁 watched, 1.4 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.4 s after type “notes about the garden” into “Search files by meaning”">

18. 👁 watched, 1.7 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.7 s after type “notes about the garden” into “Search files by meaning”">

19. 👁 watched, 1.8 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.8 s after type “notes about the garden” into “Search files by meaning”">

20. 👁 watched, 2.1 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after type “notes about the garden” into “Search files by meaning”">

21. 👁 watched, 2.3 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.3 s after type “notes about the garden” into “Search files by meaning”">

22. 👁 watched, 2.4 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.4 s after type “notes about the garden” into “Search files by meaning”">

23. 👁 watched, 2.6 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.6 s after type “notes about the garden” into “Search files by meaning”">

24. 👁 watched, 2.9 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2.9 s after type “notes about the garden” into “Search files by meaning”">

25. 👁 watched, 3 s after type “notes about the garden” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3 s after type “notes about the garden” into “Search files by meaning”">

**The screen it ended on**, after: type “notes about the garden” into “Search files by meaning”

<img src="final.png" width="512" alt="a search on the way from the hint: the final screen">
