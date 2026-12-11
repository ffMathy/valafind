# DetailsPane · a document in the pane

✅ **Holds.** With scan_0042.txt chosen (match 0.78, footer "Up to date"), the pane shows:
- the TXT icon, "scan_0042.txt" in bold, "~/Documents/Bolig" and "TXT · 176 B · Modified Today 20:30".
- "Match" with a bar filled about 78 % beside "0.78".
- "Why it matched" over a three-line excerpt, with "We negotiated the deposit down to two months of rent." highlighted.
- "Preview" over the file's text as written, on a grey panel filling the rest of the height.
- "Open", "Show in Files" and "Copy Path" in a row at the bottom.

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
- typed “Lease agreement for the flat in Bolig. …” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “lease deposit for the flat” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt (176 B) with a lease agreement text, its date set to today 20:30, found by searching "lease deposit for the flat"

**Steps** (9)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lease agreement for the flat in Bolig. …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lease agreement for the flat in Bolig. …” into “Contents”">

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

8. before: type “lease deposit for the flat” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “lease deposit for the flat” into “Search files by meaning”">

9. before: wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a document in the pane: the final screen">
