# Pacing · pausing from the launcher's menu holds new files back until the user resumes

✅ **Holds.** After choosing "Pause indexing", the banner read "Indexing paused — 0% of your files are searchable" with a "Resume" button, and the index panel's state read "Paused by you". With held-k7m2.txt saved while paused, searching "apple orchard" still gave 0 results ("No matching files") after about 45 s. After pressing Resume, clearing the search box and seeing the footer read "Up to date", searching "apple orchard" lists "held-k7m2.txt" (1 result, match 0.80).

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: pausing from the launcher's menu holds new files back until the user resumes
Given the user chose "Pause indexing" in the launcher's menu
Then a banner reads "Indexing paused — … of your files are searchable" with a "Resume" button
And the index panel's state reads "Paused by you"
When the user saves "Paused/<id>/held-<id>.txt" about an orchard of apple trees
Then searching for it does not list "held-<id>.txt", even after half a minute
When the user presses "Resume", clears the search box (while a question stands there, indexing holds back) and
waits until the footer reads "Up to date"
Then searching for "apple orchard" lists "held-<id>.txt"
```

**Test data**

- typed “Paused/k7m2/held-k7m2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes about our orchard of apple trees:…” into “Contents”
- typed “apple orchard” into “Search files by meaning”
- a text file ~/Paused/k7m2/held-k7m2.txt about an orchard of apple trees, saved while indexing was paused

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Pause indexing”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Pause indexing”">

4. after: type “Paused/k7m2/held-k7m2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Paused/k7m2/held-k7m2.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Notes about our orchard of apple trees:…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Notes about our orchard of apple trees:…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “apple orchard” into “Search files by meaning”">

8. after: wait 15 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 15 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: click “Resume”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Resume”">

12. after: type “” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “” into “Search files by meaning”">

13. after: wait 2 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 2 s">

14. after: press Control+a on “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: press Control+a on “Search files by meaning”">

15. after: press Delete on “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press Delete on “Search files by meaning”">

16. after: wait 2 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 2 s">

**The screen it ended on**, after: type “apple orchard” into “Search files by meaning”

<img src="final.png" width="512" alt="pausing from the launcher's menu holds new files back until the user resumes: the final screen">
