# DetailsPane · a document in the pane

✅ **Holds.** With scan_0042.txt as the chosen result, the pane shows its icon, "scan_0042.txt" in bold, "~/Documents/Bolig" and "TXT · 270 B · Modified Today 20:30". "Match" has a bar filled to about 79 % beside "0.79". "Why it matched" is over four lines of excerpt with "The tenant and the landlord negotiated the deposit down to two months of rent." highlighted. "Preview" is over the file's text as it was saved, on a grey panel filling the height down to the buttons "Open", "Show in Files" and "Copy Path" at the bottom. The footer reads "Up to date".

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
- typed “Lease agreement for the apartment on El…” into “Contents”
- chose “Change a file's date” in “Tool to run”
- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder”
- typed “today 20:30” into “Date and time, such as 2020-03-03 10:00…”
- typed “lease where we negotiated the deposit” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt (270 B) with a lease agreement for an apartment on Elm Street, saved once, its date set to today 20:30
- the search "lease where we negotiated the deposit", made after the footer read "Up to date"

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the apartment on El…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the apartment on El…” into “Contents”">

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

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. after: type “lease where we negotiated the deposit” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “lease where we negotiated the deposit” into “Search files by meaning”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="a document in the pane: the final screen">
