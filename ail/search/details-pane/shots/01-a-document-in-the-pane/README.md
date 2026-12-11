# DetailsPane · a document in the pane

✅ **Holds.** With scan_0042.txt the chosen (only, highlighted) result, the pane shows the document icon, "scan_0042.txt" in bold, "~/Documents/Bolig", "TXT · 267 B · Modified Today 20:30"; "Match" with a bar about 81% filled beside "0.81"; "Why it matched" over four lines of excerpt with "The tenant and landlord negotiated the deposit down to three months of rent." highlighted; "Preview" over the file's text as saved on a grey panel filling the remaining height; and the buttons "Open", "Show in Files", "Copy Path" at the bottom.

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
- typed “Lease agreement for the flat on Bolig s…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “lease where we negotiated the deposit” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt (267 B) with a lease-agreement text about negotiating the deposit, its date set to today 20:30, indexed until the footer read "Up to date"
- the search "lease where we negotiated the deposit"

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the flat on Bolig s…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the flat on Bolig s…” into “Contents”">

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

9. after: wait 2 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 2 s">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. after: type “lease where we negotiated the deposit” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “lease where we negotiated the deposit” into “Search files by meaning”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a document in the pane: the final screen">
