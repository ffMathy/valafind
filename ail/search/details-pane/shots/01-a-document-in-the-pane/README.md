# DetailsPane · a document in the pane

✅ **Holds.** The pane shows the file's icon, the name in bold, the folder, the meta line and a match row. Name: "scan_0042.txt". Folder: "~/Documents/Bolig". Meta line: "TXT · 268 B · Modified Today 20:30". Match row: "Match", a blue bar filled about 80 %, and "0.80". Under "Why it matched" are four lines of the excerpt, with "We negotiated the deposit down from three months of rent to two months after the landlord agreed the kitchen needed repairs." highlighted in light blue and bold. Under "Preview" is the file's full text as written, on a grey panel that fills the remaining height. At the bottom are the buttons "Open", "Show in Files" and "Copy Path". The footer reads "Up to date", and scan_0042.txt is the chosen result.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a document in the pane
Given a text file "scan_0042.txt" in "~/Documents/Bolig", changed today at 20:30, saved once and indexed (the
footer reads "Up to date") before the search, is the chosen result, with a match such as 0.77
Then the pane shows its icon, "scan_0042.txt" in bold, "~/Documents/Bolig", and "TXT · <its size> · Modified
Today 20:30" (a file of 266 bytes reads "266 B")
And "Match" with a bar filled as far as its match, beside the match with two decimals (for 0.77, 77 % and "0.77";
the match itself is the model's, so it differs a little from run to run)
And "Why it matched" over up to four lines of its excerpt, the explaining words highlighted
And "Preview" over the start of the file's text, as it is in the file, on a grey panel that fills the rest of the height
And at the bottom the buttons "Open", "Show in Files" and "Copy Path"
```

**Test data**

- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Nørrebr…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt (268 B) with a lease agreement about negotiating the deposit, its date set to today 20:30
- the search "the lease where we negotiated the deposit", with scan_0042.txt as the chosen result

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the flat on Nørrebr…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the flat on Nørrebr…” into “Contents”">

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

9. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

**The screen it ended on**, after: type “” into “Search files by meaning”

<img src="final.png" width="512" alt="a document in the pane: the final screen">
