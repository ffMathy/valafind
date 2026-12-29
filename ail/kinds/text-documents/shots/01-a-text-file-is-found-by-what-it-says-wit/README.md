# TextDocuments · a text file is found by what it says, with the passage that matched

✅ **Holds.** After searching "who looks after the lighthouse", the list shows "qzx-81734.txt" (1 result, 0.71) with the passage "Logbook K7RM42: the lighthouse keeper repaired the foghorn before the winter storm a…" under its name, and "Why it matched" shows it in full: "Logbook K7RM42: the lighthouse keeper repaired the foghorn before the winter storm arrived.", code included.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file is found by what it says, with the passage that matched
Given a text file with a name that means nothing, which says "Logbook <code>: the lighthouse keeper repaired the
foghorn before the winter storm arrived."
When the user searches for "who looks after the lighthouse"
Then the file is listed with that passage, code included
```

**Test data**

- typed “Documents/qzx-81734.txt” into “Path in the home folder, such as Docume…”
- typed “Logbook K7RM42: the lighthouse keeper r…” into “Contents”
- typed “who looks after the lighthouse” into “Search files by meaning”
- a text file ~/Documents/qzx-81734.txt saying "Logbook K7RM42: the lighthouse keeper repaired the foghorn before the winter storm arrived."

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/qzx-81734.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/qzx-81734.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Logbook K7RM42: the lighthouse keeper r…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Logbook K7RM42: the lighthouse keeper r…” into “Contents”">

4. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1.1 s after click “Run tool”">

5. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after click “Run tool”">

6. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3.1 s after click “Run tool”">

7. 👁 watched, 4.1 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 4.1 s after click “Run tool”">

8. 👁 watched, 5.1 s after click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 5.1 s after click “Run tool”">

9. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 6 s after click “Run tool”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 1 s after type “who looks after the lighthouse” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 1 s after type “who looks after the lighthouse” into “Search files by meaning”">

12. 👁 watched, 2.1 s after type “who looks after the lighthouse” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 2.1 s after type “who looks after the lighthouse” into “Search files by meaning”">

13. 👁 watched, 3 s after type “who looks after the lighthouse” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 3 s after type “who looks after the lighthouse” into “Search files by meaning”">

14. 👁 watched, 4.1 s after type “who looks after the lighthouse” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 4.1 s after type “who looks after the lighthouse” into “Search files by meaning”">

**The screen it ended on**, after: type “who looks after the lighthouse” into “Search files by meaning”

<img src="final.png" width="512" alt="a text file is found by what it says, with the passage that matched: the final screen">
