# ResultRow · a document's row

✅ **Holds.** The row for scan_0042.txt shows a document icon, "scan_0042.txt" in bold, and "~/Documents/Bolig · Today 20:30" under it. Under that is the start of the excerpt ("Lease agreement for the apartment at Bolig street 12, where we negotiated the deposit…"), cut with "…" at the row's end. At the right is the match "0.80" in bold, above a blue bar filled about 80 % on a light grey track.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a document's row
Given a text file "scan_0042.txt" in the folder "Documents/Bolig" of the home folder, saved today at 20:30
When it is a result, with a match such as 0.77
Then its row shows a document icon, "scan_0042.txt" in bold, "~/Documents/Bolig · Today 20:30" under it, and the start of its excerpt under that, cut with "…" at the row's end
And at the right its match with two decimals in bold, above a bar filled as far as the match (for 0.77, "0.77" and
77 %; the match itself is the model's, so it differs a little from run to run)
```

**Test data**

- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the apartment at Bo…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “lease where we negotiated the deposit” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt holding a lease agreement text, its date changed to today 20:30
- a search for "lease where we negotiated the deposit", which gave it as the one result with match 0.80

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the apartment at Bo…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the apartment at Bo…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Change a file's date” in “Tool to run”">

6. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder”">

7. after: type “today 20:30” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “today 20:30” into “Date and time, such as 2020-03-03 10:00…”">

8. after: click “Run tool”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Run tool”">

9. after: wait 1.5 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 1.5 s">

10. after: type “lease where we negotiated the deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “lease where we negotiated the deposit” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a document's row: the final screen">
