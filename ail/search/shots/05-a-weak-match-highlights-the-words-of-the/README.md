# SearchFiles · a weak match highlights the words of the question

✅ **Holds.** Searching "pineapple" lists farm.txt (score 0.66) under "Best matches by meaning". Under "Why it matched" only the word "pineapple" has the light-blue highlight. The rest of "The pineapple harvest failed in June because of the frost." and the sentences around it are not highlighted. This was still true after waiting for the second pass.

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
- typed “20000” into “Characters of filler before the ending,…”
- typed “The pineapple harvest failed in June be…” into “The ending, a sentence”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/farm.txt” into “Path in the home folder, such as .confi…”
- chose “Save a text file” in “Tool to run”
- typed “The morning began with a thick fog roll…” into “Contents”
- typed “pineapple” into “Search files by meaning”
- ~/Documents/farm.txt: 18 weather sentences (fog, rain, frost, snow, wind…) with one sentence "The pineapple harvest failed in June because of the frost." in the middle

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

4. after: type “20000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “20000” into “Characters of filler before the ending,…”">

5. after: type “The pineapple harvest failed in June be…” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The pineapple harvest failed in June be…” into “The ending, a sentence”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “Show a file of the home folder” in “Tool to run”">

8. after: type “Documents/farm.txt” into “Path in the home folder, such as .confi…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/farm.txt” into “Path in the home folder, such as .confi…”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-11.png" width="512" alt="step 11: after: choose “Save a text file” in “Tool to run”">

12. after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Documents/farm.txt” into “Path in the home folder, such as Docume…”">

13. after: type “The morning began with a thick fog roll…” into “Contents”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “The morning began with a thick fog roll…” into “Contents”">

14. after: click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Run tool”">

15. after: wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 2 s">

16. after: type “pineapple” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “pineapple” into “Search files by meaning”">

**The screen it ended on**, after: wait 2.5 s

<img src="final.png" width="512" alt="a weak match highlights the words of the question: the final screen">
