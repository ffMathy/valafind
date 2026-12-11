# TextDocuments · only the first part of a long document is searched

✅ **Holds.** The footer read "Up to date" before the search. Searching "an astronaut repairing a solar panel" lists notes-0931.txt (TXT · 39 KB, match 0.53). Its passage, the "Why it matched" text and the Preview (which is cut off with "…") all show only "Plain filler words follow here, carrying nothing in particular." The code ZQ-4417 appears nowhere on screen or in the accessibility tree.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: only the first part of a long document is searched
Given a text file of 40,000 characters of filler, ending "The astronaut floated outside the space station to
repair a solar panel, mission <code>.", indexed (the footer reads "Up to date") before the search
When the user searches for "an astronaut repairing a solar panel"
Then the code is not shown anywhere
```

**Test data**

- chose “Save a long text file” in “Tool to run”
- typed “Documents/notes-0931.txt” into “Path in the home folder, such as Docume…”
- typed “40000” into “Characters of filler before the ending,…”
- typed “The astronaut floated outside the space…” into “The ending, a sentence”
- typed “an astronaut repairing a solar panel” into “Search files by meaning”
- ~/Documents/notes-0931.txt: 40,000 characters of filler ending "The astronaut floated outside the space station to repair a solar panel, mission ZQ-4417." (40,091 characters)

**Steps** (24)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save a long text file” in “Tool to run”">

2. before: type “Documents/notes-0931.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/notes-0931.txt” into “Path in the home folder, such as Docume…”">

3. before: type “40000” into “Characters of filler before the ending,…”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “40000” into “Characters of filler before the ending,…”">

4. before: type “The astronaut floated outside the space…” into “The ending, a sentence”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “The astronaut floated outside the space…” into “The ending, a sentence”">

5. before: click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Run tool”">

6. before: wait 3 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 3 s">

7. 👁 watched, 1.5 s after wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.5 s after wait 3 s">

8. 👁 watched, 3 s after wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 3 s after wait 3 s">

9. 👁 watched, 4.5 s after wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 4.5 s after wait 3 s">

10. 👁 watched, 6 s after wait 3 s<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 6 s after wait 3 s">

11. 👁 watched, 7.5 s after wait 3 s<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 7.5 s after wait 3 s">

12. 👁 watched, wait 5 s<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, wait 5 s">

13. 👁 watched, 2.5 s after wait 5 s<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 2.5 s after wait 5 s">

14. 👁 watched, 5 s after wait 5 s<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 5 s after wait 5 s">

15. 👁 watched, 7.5 s after wait 5 s<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 7.5 s after wait 5 s">

16. 👁 watched, 10 s after wait 5 s<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 10 s after wait 5 s">

17. before: wait 10 s<br>
   <img src="step-17.png" width="320" alt="step 17: before: wait 10 s">

18. 👁 watched, 2.5 s after wait 10 s<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 2.5 s after wait 10 s">

19. 👁 watched, 5 s after wait 10 s<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 5 s after wait 10 s">

20. 👁 watched, 7.5 s after wait 10 s<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 7.5 s after wait 10 s">

21. 👁 watched, type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, type “an astronaut repairing a solar panel” into “Search files by meaning”">

22. 👁 watched, 1.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 1.1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

23. 👁 watched, 2 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 2 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

24. 👁 watched, 3 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 3 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="only the first part of a long document is searched: the final screen">
