# DetailsPane · the pane follows the choice

✅ **Holds.** After choosing tractor_manual.txt (its row is highlighted), the pane shows "tractor_manual.txt", "~/Documents", "TXT · 3 KB · Modified Today 12:11", match 0.74 and its own excerpt ending "This manual explains how to repair the tractor engine and change its oil." Its preview is at the top: the first line is fully visible and the scroll bar is at its top, although the preview of tractor_parts.txt had been scrolled down before the choice.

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
- typed “Documents/tractor_manual.txt” into “Path in the home folder, such as Docume…”
- typed “3000” into “Characters of filler before the ending,…”
- typed “This manual explains how to repair the …” into “The ending, a sentence”
- typed “Documents/tractor_parts.txt” into “Path in the home folder, such as Docume…”
- typed “This catalogue lists spare parts for th…” into “The ending, a sentence”
- typed “tractor engine” into “Search files by meaning”
- ~/Documents/tractor_manual.txt: 3000 characters of filler, then "This manual explains how to repair the tractor engine and change its oil."
- ~/Documents/tractor_parts.txt: 3000 characters of filler, then "This catalogue lists spare parts for the tractor engine and their prices."
- Both saved while the search box was empty and indexed (footer "Up to date") before searching "tractor engine"

**Steps** (12)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/tractor_manual.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/tractor_manual.txt” into “Path in the home folder, such as Docume…”">

4. after: type “3000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “3000” into “Characters of filler before the ending,…”">

5. after: type “This manual explains how to repair the …” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “This manual explains how to repair the …” into “The ending, a sentence”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/tractor_parts.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/tractor_parts.txt” into “Path in the home folder, such as Docume…”">

8. after: type “This catalogue lists spare parts for th…” into “The ending, a sentence”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “This catalogue lists spare parts for th…” into “The ending, a sentence”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 8 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 8 s">

11. after: type “tractor engine” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “tractor engine” into “Search files by meaning”">

12. after: click “Page down”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Page down”">

**The screen it ended on**, after: click “tractor_manual.txt”

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
