# WatchChanges · a deleted file disappears from the results

✅ **Holds.** Before deleting, searching "polar bear ice" listed deleted-k7q2.txt (match 0.72). After deleting ~/Inbox/k7q2/deleted-k7q2.txt with the desktop tool (status "Delete a file: done"), the same search shows "0 results · 2 ms" and "No matching files" within about 2 seconds, and still did 8 s later; deleted-k7q2.txt is no longer listed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a deleted file disappears from the results
Given "Inbox/<id>/deleted-<id>.txt" about a polar bear on the ice is listed when searching for it
When the user deletes it
Then searching for "polar bear ice" soon no longer lists "deleted-<id>.txt"
```

**Test data**

- typed “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”
- typed “A polar bear walks slowly across the se…” into “Contents”
- typed “polar bear ice” into “Search files by meaning”
- chose “Delete a file” in “Tool to run”
- typed “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”
- a text file ~/Inbox/k7q2/deleted-k7q2.txt about a polar bear walking across the sea ice, then deleted

**Steps** (20)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder, such as Docume…”">

2. before: type “A polar bear walks slowly across the se…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “A polar bear walks slowly across the se…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “polar bear ice” into “Search files by meaning”">

5. before: type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “polar bear ice” into “Search files by meaning”">

6. 👁 watched, 1 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1 s after type “polar bear ice” into “Search files by meaning”">

7. 👁 watched, 2 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 2 s after type “polar bear ice” into “Search files by meaning”">

8. 👁 watched, choose “Delete a file” in “Tool to run”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, choose “Delete a file” in “Tool to run”">

9. before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Inbox/k7q2/deleted-k7q2.txt” into “Path in the home folder”">

10. before: click “Run tool”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Run tool”">

11. before: wait 1.5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 1.5 s">

12. before: type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “polar bear ice” into “Search files by meaning”">

13. 👁 watched, 1 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1 s after type “polar bear ice” into “Search files by meaning”">

14. 👁 watched, 2 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 2 s after type “polar bear ice” into “Search files by meaning”">

15. 👁 watched, 3 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 3 s after type “polar bear ice” into “Search files by meaning”">

16. 👁 watched, 4 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 4 s after type “polar bear ice” into “Search files by meaning”">

17. 👁 watched, 5 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 5 s after type “polar bear ice” into “Search files by meaning”">

18. 👁 watched, 6 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 6 s after type “polar bear ice” into “Search files by meaning”">

19. 👁 watched, 7 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 7 s after type “polar bear ice” into “Search files by meaning”">

20. 👁 watched, 8 s after type “polar bear ice” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 8 s after type “polar bear ice” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a deleted file disappears from the results: the final screen">
