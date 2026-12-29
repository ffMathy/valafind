# ResultRow · the chosen row

✅ **Holds.** The chosen row, house_rules.txt, has a light blue background while the scan_0042.txt row is white, and the details pane beside the list shows house_rules.txt (~/Documents/Bolig, match 0.66, its text in the preview). Before the click, scan_0042.txt was the light blue row and the pane showed that file, so the pane follows the choice.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the apartment. The …” into “Contents”
- typed “Documents/Bolig/house_rules.txt” into “Path in the home folder, such as Docume…”
- typed “House rules for the apartment building.…” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- a text file ~/Documents/Bolig/scan_0042.txt about a lease agreement and its negotiated deposit
- a text file ~/Documents/Bolig/house_rules.txt with house rules for the apartment building
- a search for "the lease where we negotiated the deposit", which gave both files as results

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Lease agreement for the apartment. The …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Lease agreement for the apartment. The …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/Bolig/house_rules.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/Bolig/house_rules.txt” into “Path in the home folder, such as Docume…”">

6. after: type “House rules for the apartment building.…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “House rules for the apartment building.…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

**The screen it ended on**, after: click “house_rules.txt”

<img src="final.png" width="512" alt="the chosen row: the final screen">
