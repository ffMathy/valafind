# ResultRow · a document's row

✅ **Holds.** The result row shows a grey text-document icon and "scan_0042.txt" in bold. Under it is "~/Documents/Bolig · Today 20:30". Under that, the excerpt starts "…husleje, og udlejer accepterede at depositum betales tilbage senest fire uger efter frafl…" and is cut with "…" at the row's end. On the right the match is "0.83" in bold, above a blue bar filled about 83 % of its grey track. The match comes from the model, so 0.83 stands in for the scenario's example of 0.77.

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
- typed “Lejekontrakt for lejligheden på Bolig v…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt with a Danish lease text about negotiating the deposit, its date set to today 20:30
- the search "the lease where we negotiated the deposit"

**Steps** (12)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lejekontrakt for lejligheden på Bolig v…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lejekontrakt for lejligheden på Bolig v…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: choose “Change a file's date” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Change a file's date” in “Tool to run”">

5. before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder”">

6. before: type “today 20:30” into “Date and time, such as 2020-03-03 10:00…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “today 20:30” into “Date and time, such as 2020-03-03 10:00…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. 👁 watched, 1.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 1.2 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, wait 5 s<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, wait 5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a document's row: the final screen">
