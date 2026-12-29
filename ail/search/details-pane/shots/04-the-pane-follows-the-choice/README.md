# DetailsPane · the pane follows the choice

✅ **Holds.** After choosing tractor_repair.txt, the pane shows that file (name "tractor_repair.txt", "~/Documents", "TXT · 3 KB · Modified Today 09:18", match 0.72, the excerpt ending "The tractor engine was repaired in the workshop with a new fuel pump."), and its preview is at the top: the scrollbar thumb is at the top and the scroll bar says only "more below", though the preview of tractor_purchase.txt had been scrolled down just before.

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
- typed “Documents/tractor_repair.txt” into “Path in the home folder, such as Docume…”
- typed “3000” into “Characters of filler before the ending,…”
- typed “The tractor engine was repaired in the …” into “The ending, a sentence”
- typed “Documents/tractor_purchase.txt” into “Path in the home folder, such as Docume…”
- typed “We bought a used tractor from the deale…” into “The ending, a sentence”
- typed “tractor” into “Search files by meaning”
- ~/Documents/tractor_repair.txt: 3000 characters of filler, then "The tractor engine was repaired in the workshop with a new fuel pump.", saved while the search box was empty
- ~/Documents/tractor_purchase.txt: 3000 characters of filler, then "We bought a used tractor from the dealer for the farm.", saved while the search box was empty
- a search for "tractor" with both files as results, after the footer read "Up to date", the first result's preview scrolled down before choosing the second

**Steps** (13)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/tractor_repair.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/tractor_repair.txt” into “Path in the home folder, such as Docume…”">

4. after: type “3000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “3000” into “Characters of filler before the ending,…”">

5. after: type “The tractor engine was repaired in the …” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The tractor engine was repaired in the …” into “The ending, a sentence”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/tractor_purchase.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/tractor_purchase.txt” into “Path in the home folder, such as Docume…”">

8. after: type “We bought a used tractor from the deale…” into “The ending, a sentence”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “We bought a used tractor from the deale…” into “The ending, a sentence”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. after: type “tractor” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “tractor” into “Search files by meaning”">

12. after: press Tab on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Tab on “Search files by meaning”">

13. after: click “Page down”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Page down”">

**The screen it ended on**, after: click “tractor_repair.txt”

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
