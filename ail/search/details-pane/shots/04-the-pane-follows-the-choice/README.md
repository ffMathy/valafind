# DetailsPane · the pane follows the choice

✅ **Holds.** After I scrolled tractor_parts_b.txt's preview down ('Page down') and then clicked tractor_parts_a.txt in the list, the pane changed to that file. It shows 'tractor_parts_a.txt', '~/Documents', 'TXT · 5.9 KB · Modified Today 08:31' and Match 0.81, the same as the chosen row. Its preview starts at the file's first line ('Plain filler words follow here, …') and the scrollbar thumb sits at the top of the track, so the preview is scrolled to the top.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the pane follows the choice
Given two or more results, their files indexed before the search (saved while the search box was empty, then the
footer read "Up to date")
When the user chooses another result
Then the pane shows that file, its preview scrolled to the top
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- typed “Documents/tractor_parts_a.txt” into “Path in the home folder, such as Docume…”
- typed “6000” into “Characters of filler before the ending,…”
- typed “This file lists tractor parts for the w…” into “The ending, a sentence”
- typed “Documents/tractor_parts_b.txt” into “Path in the home folder, such as Docume…”
- typed “tractor parts for the workshop” into “Search files by meaning”
- ~/Documents/tractor_parts_a.txt: 6000 characters of filler, then 'This file lists tractor parts for the workshop: gearbox, clutch plate and hydraulic pump.'
- ~/Documents/tractor_parts_b.txt: the same text
- both files saved with the search box empty, indexed until the footer read 'Up to date', then searched 'tractor parts for the workshop' (2 results)

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a long text file” in “Tool to run”">

2. before: type “Documents/tractor_parts_a.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/tractor_parts_a.txt” into “Path in the home folder, such as Docume…”">

3. before: type “6000” into “Characters of filler before the ending,…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “6000” into “Characters of filler before the ending,…”">

4. before: type “This file lists tractor parts for the w…” into “The ending, a sentence”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “This file lists tractor parts for the w…” into “The ending, a sentence”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “Documents/tractor_parts_b.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Documents/tractor_parts_b.txt” into “Path in the home folder, such as Docume…”">

7. before: click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Run tool”">

8. before: wait 4 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 4 s">

9. before: wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 5 s">

10. before: wait 5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 5 s">

11. before: wait 8 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 8 s">

12. before: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “tractor parts for the workshop” into “Search files by meaning”">

13. before: wait 3 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 3 s">

14. before: click “Page down”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Page down”">

15. before: click “tractor_parts_a.txt”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “tractor_parts_a.txt”">

16. before: wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the pane follows the choice: the final screen">
