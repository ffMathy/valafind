# Pacing · pausing from the launcher's menu holds new files back until the user resumes

✅ **Holds.** While paused the banner read "Indexing paused — … of your files are searchable" with a "Resume" button, and the index panel's state read "Paused by you". I then saved ~/Paused/q7k2/held-q7k2.txt about an apple orchard. Searching "apple orchard" for 30 s did not list held-q7k2.txt. After I pressed Resume and cleared the search box, the footer read "Up to date". Searching "apple orchard" now lists held-q7k2.txt (1 result, match 0.77, ~/Paused/q7k2).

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

- typed “Paused/q7k2/held-q7k2.txt” into “Path in the home folder, such as Docume…”
- typed “Notes from our apple orchard: the rows …” into “Contents”
- typed “apple orchard” into “Search files by meaning”
- a text file ~/Paused/q7k2/held-q7k2.txt about an apple orchard, saved while indexing was paused

**Steps** (14)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Pause indexing”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Pause indexing”">

4. after: type “Paused/q7k2/held-q7k2.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Paused/q7k2/held-q7k2.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Notes from our apple orchard: the rows …” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Notes from our apple orchard: the rows …” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “apple orchard” into “Search files by meaning”">

8. after: wait 30 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 30 s">

9. after: click “Resume”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Resume”">

10. after: type “” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “” into “Search files by meaning”">

11. after: press Control+a on “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: press Control+a on “Search files by meaning”">

12. after: press Backspace on “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: press Backspace on “Search files by meaning”">

13. after: press Backspace on “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press Backspace on “Search files by meaning”">

14. after: type “apple orchard” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “apple orchard” into “Search files by meaning”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="pausing from the launcher's menu holds new files back until the user resumes: the final screen">
