# LauncherMessages · a search on the way from the hint

✅ **Holds.** Before typing, the hint showed the title "Search your files by meaning". After typing the question, the watched screens from 2.0 s to 3.0 s show the hint's title reading "Searching…" while no results had come. Then the list showed "3 results · 300 ms" with lease-notes.txt first, and the hint was gone.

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

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Lease notes: we negotiated the deposit …” into “Contents”
- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “5” into “How many, such as 200”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- ~/Documents/lease-notes.txt containing "Lease notes: we negotiated the deposit down to one month of rent with the landlord."
- 5 notes saved in ~/Notes (note-1.txt … note-5.txt)

**Steps** (23)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lease notes: we negotiated the deposit …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lease notes: we negotiated the deposit …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Save many text files” in “Tool to run”">

5. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Notes” into “Folder in the home folder, such as Notes”">

6. before: type “5” into “How many, such as 200”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “5” into “How many, such as 200”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. 👁 watched, 0.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 0.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, 0.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 0.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

13. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

14. 👁 watched, 1.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

15. 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

16. 👁 watched, 1.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 1.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

17. 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 1.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

18. 👁 watched, 2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

19. 👁 watched, 2.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 2.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. 👁 watched, 2.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 2.4 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

22. 👁 watched, 2.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 2.8 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

23. 👁 watched, 3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a search on the way from the hint: the final screen">
