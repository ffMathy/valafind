# DetailsPane · the pane follows the choice

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the pane follows the choice
Given two or more results, their files indexed before the search
When the user chooses another result
Then the pane shows that file, its preview scrolled to the top
```

**Test data**

- typed “Documents/lease_deposit.txt” into “Path in the home folder, such as Docume…”
- typed “Lease agreement for the flat on Elm Str…” into “Contents”
- chose “Save a long text file” in “Tool to run”
- typed “Documents/rental_deposit_notes.txt” into “Path in the home folder, such as Docume…”
- typed “6000” into “Characters of filler before the ending,…”
- typed “Notes about the rental deposit we negot…” into “The ending, a sentence”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- typed “the deposit we negotiated with the land…” into “Search files by meaning”
- chose “Save a text file” in “Tool to run”
- typed “Documents/deposit_receipt.txt” into “Path in the home folder, such as Docume…”
- typed “Receipt for the rental deposit paid to …” into “Contents”
- chose “Delete a file” in “Tool to run”
- typed “Documents/rental_deposit_notes.txt” into “Path in the home folder”
- chose “List the home folder” in “Tool to run”

**Steps** (30)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/lease_deposit.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/lease_deposit.txt” into “Path in the home folder, such as Docume…”">

2. before: type “Lease agreement for the flat on Elm Str…” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Lease agreement for the flat on Elm Str…” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-04.png" width="320" alt="step 4: before: choose “Save a long text file” in “Tool to run”">

5. before: type “Documents/rental_deposit_notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “Documents/rental_deposit_notes.txt” into “Path in the home folder, such as Docume…”">

6. before: type “6000” into “Characters of filler before the ending,…”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “6000” into “Characters of filler before the ending,…”">

7. before: type “Notes about the rental deposit we negot…” into “The ending, a sentence”<br>
   <img src="step-07.png" width="320" alt="step 7: before: type “Notes about the rental deposit we negot…” into “The ending, a sentence”">

8. before: click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: before: click “Run tool”">

9. before: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “the lease where we negotiated the depos…” into “Search files by meaning”">

10. before: wait 3 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 3 s">

11. before: wait 5 s<br>
   <img src="step-11.png" width="320" alt="step 11: before: wait 5 s">

12. before: wait 5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 5 s">

13. before: wait 8 s<br>
   <img src="step-13.png" width="320" alt="step 13: before: wait 8 s">

14. before: wait 10 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 10 s">

15. before: wait 15 s<br>
   <img src="step-15.png" width="320" alt="step 15: before: wait 15 s">

16. before: type “the deposit we negotiated with the land…” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: before: type “the deposit we negotiated with the land…” into “Search files by meaning”">

17. before: wait 20 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 20 s">

18. before: choose “Save a text file” in “Tool to run”<br>
   <img src="step-18.png" width="320" alt="step 18: before: choose “Save a text file” in “Tool to run”">

19. before: type “Documents/deposit_receipt.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “Documents/deposit_receipt.txt” into “Path in the home folder, such as Docume…”">

20. before: type “Receipt for the rental deposit paid to …” into “Contents”<br>
   <img src="step-20.png" width="320" alt="step 20: before: type “Receipt for the rental deposit paid to …” into “Contents”">

21. before: click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Run tool”">

22. before: wait 8 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 8 s">

23. before: wait 10 s<br>
   <img src="step-23.png" width="320" alt="step 23: before: wait 10 s">

24. before: choose “Delete a file” in “Tool to run”<br>
   <img src="step-24.png" width="320" alt="step 24: before: choose “Delete a file” in “Tool to run”">

25. before: type “Documents/rental_deposit_notes.txt” into “Path in the home folder”<br>
   <img src="step-25.png" width="320" alt="step 25: before: type “Documents/rental_deposit_notes.txt” into “Path in the home folder”">

26. before: click “Run tool”<br>
   <img src="step-26.png" width="320" alt="step 26: before: click “Run tool”">

27. before: wait 5 s<br>
   <img src="step-27.png" width="320" alt="step 27: before: wait 5 s">

28. before: wait 8 s<br>
   <img src="step-28.png" width="320" alt="step 28: before: wait 8 s">

29. before: choose “List the home folder” in “Tool to run”<br>
   <img src="step-29.png" width="320" alt="step 29: before: choose “List the home folder” in “Tool to run”">

30. before: click “Run tool”<br>
   <img src="step-30.png" width="320" alt="step 30: before: click “Run tool”">

**The screen it ended on**

<img src="final.png" width="480" alt="the pane follows the choice: the final screen">
