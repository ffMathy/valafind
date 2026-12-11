# DetailsPane · the pane follows the choice

✅ **Holds.** After scrolling compost_guide.txt's preview down with Page down, I chose compost_notes.txt. The pane now shows "compost_notes.txt", "~/Documents", "TXT · 39 KB · Modified Today 08:06" and Match 0.65. Its Preview begins with the file's first text, and the scrollbar thumb is at the top of the track.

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
- typed “Documents/compost_guide.txt” into “Path in the home folder, such as Docume…”
- typed “40000” into “Characters of filler before the ending,…”
- typed “This guide explains how to make garden …” into “The ending, a sentence”
- typed “Documents/compost_notes.txt” into “Path in the home folder, such as Docume…”
- typed “These notes describe turning a garden c…” into “The ending, a sentence”
- typed “garden compost from kitchen scraps” into “Search files by meaning”
- ~/Documents/compost_guide.txt: 40,000 characters of filler ending "This guide explains how to make garden compost from kitchen scraps."
- ~/Documents/compost_notes.txt: 40,000 characters of filler ending "These notes describe turning a garden compost heap of kitchen scraps."
- both saved while the search box was empty and indexed (footer "Up to date") before searching "garden compost from kitchen scraps"

**Steps** (18)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a long text file” in “Tool to run”">

2. before: type “Documents/compost_guide.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/compost_guide.txt” into “Path in the home folder, such as Docume…”">

3. before: type “40000” into “Characters of filler before the ending,…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “40000” into “Characters of filler before the ending,…”">

4. before: type “This guide explains how to make garden …” into “The ending, a sentence”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “This guide explains how to make garden …” into “The ending, a sentence”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “Documents/compost_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “Documents/compost_notes.txt” into “Path in the home folder, such as Docume…”">

7. before: type “These notes describe turning a garden c…” into “The ending, a sentence”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “These notes describe turning a garden c…” into “The ending, a sentence”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 3 s">

10. before: wait 5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 5 s">

11. before: wait 8 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 8 s">

12. before: wait 10 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 10 s">

13. before: wait 10 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 10 s">

14. before: wait 10 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 10 s">

15. before: wait 2 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 2 s">

16. before: click “Page down”<br>
   <img src="step-16.png" width="320" alt="step 16: before: click “Page down”">

17. before: click “compost_notes.txt”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “compost_notes.txt”">

18. before: wait 1.5 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the pane follows the choice: the final screen">
