# ResultRow · the chosen row

✅ **Holds.** The clicked row "meeting_notes.txt" (~/Documents · Today 00:47, 0.60) has a light blue background. The details pane beside the list shows the same file: "meeting_notes.txt", "~/Documents", "TXT · 82 B · Modified Today 00:47", Match 0.60, and its excerpt.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the chosen row
Then the chosen row has a light blue background, and the details pane beside the list shows that file
```

**Test data**

- typed “notes” into “Search files by meaning”
- typed “Documents/meeting_notes.txt” into “Path in the home folder, such as Docume…”
- typed “Meeting notes: we agreed on the project…” into “Contents”
- typed “meeting notes project budget” into “Search files by meaning”
- typed “meeting notes” into “Search files by meaning”
- chose “Copy a sample file” in “Tool to run”
- typed “invoice.png” into “Sample: speech.wav or speech.mp3 (a wea…”
- typed “Pictures/invoice.png” into “Path in the home folder”
- typed “invoice” into “Search files by meaning”
- a text file ~/Documents/meeting_notes.txt saved through the desktop tools, with the contents "Meeting notes: we agreed on the project budget and the next steps for the launch."
- a sample picture copied to ~/Pictures/invoice.png (not indexed yet, not used)

**Steps** (22)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “notes” into “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “notes” into “Search files by meaning”">

2. before: type “Documents/meeting_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/meeting_notes.txt” into “Path in the home folder, such as Docume…”">

3. before: type “Meeting notes: we agreed on the project…” into “Contents”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Meeting notes: we agreed on the project…” into “Contents”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “meeting notes project budget” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “meeting notes project budget” into “Search files by meaning”">

6. 👁 watched, 1.1 s after type “meeting notes project budget” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.1 s after type “meeting notes project budget” into “Search files by meaning”">

7. 👁 watched, 2.1 s after type “meeting notes project budget” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 2.1 s after type “meeting notes project budget” into “Search files by meaning”">

8. 👁 watched, wait 5 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, wait 5 s">

9. before: wait 8 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 8 s">

10. before: wait 15 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 15 s">

11. before: type “meeting notes” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: before: type “meeting notes” into “Search files by meaning”">

12. 👁 watched, 2.1 s after type “meeting notes” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 2.1 s after type “meeting notes” into “Search files by meaning”">

13. 👁 watched, 4.1 s after type “meeting notes” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 4.1 s after type “meeting notes” into “Search files by meaning”">

14. 👁 watched, wait 20 s<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, wait 20 s">

15. before: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-15.png" width="320" alt="step 15: before: choose “Copy a sample file” in “Tool to run”">

16. before: type “invoice.png” into “Sample: speech.wav or speech.mp3 (a wea…”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “invoice.png” into “Sample: speech.wav or speech.mp3 (a wea…”">

17. before: type “Pictures/invoice.png” into “Path in the home folder”<br>
   <img src="step-17.png" width="320" alt="step 17: before: type “Pictures/invoice.png” into “Path in the home folder”">

18. before: click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: before: click “Run tool”">

19. before: type “invoice” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “invoice” into “Search files by meaning”">

20. 👁 watched, 1.1 s after type “invoice” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 1.1 s after type “invoice” into “Search files by meaning”">

21. 👁 watched, 2.1 s after type “invoice” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 2.1 s after type “invoice” into “Search files by meaning”">

22. 👁 watched, click “meeting_notes.txt”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, click “meeting_notes.txt”">

**The screen it ended on**

<img src="final.png" width="480" alt="the chosen row: the final screen">
