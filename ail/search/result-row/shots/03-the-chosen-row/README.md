# ResultRow · the chosen row

✅ **Holds.** After choosing rent_notes.txt, its row has a light blue background while the scan_0042.txt row is white, and the details pane beside the list shows "rent_notes.txt", "~/Documents/Bolig", match 0.72 and that file's text. Before that, the first row, scan_0042.txt, was the chosen one, light blue and shown in the pane.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”
- typed “The lease for the apartment: we negotia…” into “Contents”
- typed “Documents/Bolig/rent_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about rent: the monthly rent is p…” into “Contents”
- typed “lease deposit” into “Search files by meaning”
- ~/Documents/Bolig/scan_0042.txt, a text file about the apartment lease and its negotiated deposit
- ~/Documents/Bolig/rent_notes.txt, a text file about the monthly rent and the deposit being returned
- a search for "lease deposit" that finds both files

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/Bolig/scan_0042.txt” into “Path in the home folder, such as Docume…”">

3. after: type “The lease for the apartment: we negotia…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The lease for the apartment: we negotia…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/Bolig/rent_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/Bolig/rent_notes.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Notes about rent: the monthly rent is p…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Notes about rent: the monthly rent is p…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: type “lease deposit” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “lease deposit” into “Search files by meaning”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

**The screen it ended on**, after: click “rent_notes.txt”

<img src="final.png" width="512" alt="the chosen row: the final screen">
