# ResultRow · a document's row

✅ **Holds.** The scan_0042.txt row shows a document icon, "scan_0042.txt" in bold, "~/Documents/Bolig · Today 20:30" under it, and the excerpt "Lease agreement for the flat in Vesterbro: the tenant and the landlord negotiated the de…" cut with … at the row's end. At the right is the match "0.80" in bold (the model's match, close to 0.77) above a bar filled to about 80 % of its track.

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
- typed “Lease agreement for the flat in Vesterb…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt holding a lease agreement about negotiating the deposit, dated today at 20:30
- the search "the lease where we negotiated the deposit"

**Steps** (9)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lease agreement for the flat in Vesterb…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lease agreement for the flat in Vesterb…” into “Contents”">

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

9. before: wait 2 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 2 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a document's row: the final screen">
