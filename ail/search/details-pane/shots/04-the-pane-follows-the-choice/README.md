# DetailsPane · the pane follows the choice

✅ **Holds.** With tractor_repair.txt chosen and its preview scrolled down (scrollbar mid-way), choosing tractor_engine.txt made the pane show "tractor_engine.txt", "~/Documents", "TXT · 3 KB · Modified Today 12:29", match 0.74 and its own excerpt about the new fuel pump; its preview starts at the first line with the scrollbar at the top.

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
- typed “The tractor repair took two days becaus…” into “The ending, a sentence”
- typed “Documents/tractor_engine.txt” into “Path in the home folder, such as Docume…”
- typed “The tractor repair was finished after t…” into “The ending, a sentence”
- typed “tractor repair” into “Search files by meaning”
- ~/Documents/tractor_repair.txt: 3000 characters of filler, then "The tractor repair took two days because the gearbox had to be replaced."
- ~/Documents/tractor_engine.txt: 3000 characters of filler, then "The tractor repair was finished after the engine got a new fuel pump."
- Both files saved while the search box was empty, and the footer read "Up to date" before searching "tractor repair"
- The first result's preview scrolled down with Page down before choosing the other result

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/tractor_repair.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/tractor_repair.txt” into “Path in the home folder, such as Docume…”">

4. after: type “3000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “3000” into “Characters of filler before the ending,…”">

5. after: type “The tractor repair took two days becaus…” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The tractor repair took two days becaus…” into “The ending, a sentence”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/tractor_engine.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/tractor_engine.txt” into “Path in the home folder, such as Docume…”">

8. after: type “The tractor repair was finished after t…” into “The ending, a sentence”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “The tractor repair was finished after t…” into “The ending, a sentence”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 3 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 3 s">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

12. after: type “tractor repair” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “tractor repair” into “Search files by meaning”">

13. after: wait 3 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 3 s">

14. after: click “Page down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Page down”">

15. 👁 watched, 0.6 s after click “tractor_engine.txt”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “tractor_engine.txt”">

16. 👁 watched, 1 s after click “tractor_engine.txt”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “tractor_engine.txt”">

17. 👁 watched, 1.5 s after click “tractor_engine.txt”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.5 s after click “tractor_engine.txt”">

18. 👁 watched, 2 s after click “tractor_engine.txt”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2 s after click “tractor_engine.txt”">

**The screen it ended on**, after: click “tractor_engine.txt”

<img src="final.png" width="512" alt="the pane follows the choice: the final screen">
