# SearchFiles · a blank question shows the hint again

✅ **Holds.** Searching "meeting notes about the launch" listed a result. After the question was deleted (select all, then Backspace), the result list is gone and the hint "Search your files by meaning" with its description is shown under "Best matches by meaning".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a blank question shows the hint again
Given results are shown
When the user deletes the question, or types only spaces
Then the results go and "Search your files by meaning" is shown
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we agreed to move the pr…” into “Contents”
- typed “meeting notes” into “Search files by meaning”
- typed “meeting notes about the launch” into “Search files by meaning”
- a text file ~/Documents/meeting-notes.txt: "Meeting notes: we agreed to move the product launch to March and hire two more engineers."

**Steps** (17)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “notes” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “notes” into “Search files by meaning”">

3. after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/meeting-notes.txt” into “Path in the home folder, such as Docume…”">

4. after: type “Meeting notes: we agreed to move the pr…” into “Contents”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Meeting notes: we agreed to move the pr…” into “Contents”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “meeting notes” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “meeting notes” into “Search files by meaning”">

7. after: wait 5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 5 s">

8. after: wait 10 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 10 s">

9. after: wait 15 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 15 s">

10. after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s, not the 20 s asked for: a wait is at most 15 s, so a longer one takes several">

11. after: wait 15 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 15 s">

12. after: wait 15 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 15 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. after: type “meeting notes about the launch” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “meeting notes about the launch” into “Search files by meaning”">

15. after: wait 2 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 2 s">

16. after: type “” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: after: type “” into “Search files by meaning”">

17. after: press Control+a on “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Control+a on “Search files by meaning”">

**The screen it ended on**, after: press Backspace on “Search files by meaning”

<img src="final.png" width="512" alt="a blank question shows the hint again: the final screen">
