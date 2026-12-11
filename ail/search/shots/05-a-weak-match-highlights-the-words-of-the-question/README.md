# SearchFiles · a weak match highlights the words of the question

✅ **Holds.** Searching "pineapple" lists farm.txt (score 0.69). Under "Why it matched" the excerpt ends "…Plain filler words follow here, The pineapple harvest failed in June because of the frost." Only the word "pineapple" has the blue highlight; the words around it ("The", "harvest failed in June…") and the filler are not highlighted. Caveat: the desktop tool's filler is generic text ("Plain filler words follow here…"), not text about the weather.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a weak match highlights the words of the question
Given a long file "farm.txt" about the weather, with one sentence "The pineapple harvest failed in June because of the frost."
When the user searches for "pineapple"
Then the word "pineapple" is highlighted, and the words around it are not
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- typed “Documents/farm.txt” into “Path in the home folder, such as Docume…”
- typed “4000” into “Characters of filler before the ending,…”
- typed “The pineapple harvest failed in June be…” into “The ending, a sentence”
- typed “pineapple” into “Search files by meaning”
- ~/Documents/farm.txt: about 4000 characters of plain filler text ending with the sentence "The pineapple harvest failed in June because of the frost." (4060 characters in all)

**Steps** (15)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a long text file” in “Tool to run”">

2. before: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

3. before: type “4000” into “Characters of filler before the ending,…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “4000” into “Characters of filler before the ending,…”">

4. before: type “The pineapple harvest failed in June be…” into “The ending, a sentence”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “The pineapple harvest failed in June be…” into “The ending, a sentence”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: type “pineapple” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “pineapple” into “Search files by meaning”">

7. 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.1 s after type “pineapple” into “Search files by meaning”">

8. 👁 watched, 2 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2 s after type “pineapple” into “Search files by meaning”">

9. 👁 watched, wait 5 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, wait 5 s">

10. before: type “” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “” into “Search files by meaning”">

11. before: press Backspace on “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: press Backspace on “Search files by meaning”">

12. before: type “pineapple” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: before: type “pineapple” into “Search files by meaning”">

13. 👁 watched, 1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1 s after type “pineapple” into “Search files by meaning”">

14. 👁 watched, 2 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 2 s after type “pineapple” into “Search files by meaning”">

15. 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 3.1 s after type “pineapple” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="a weak match highlights the words of the question: the final screen">
