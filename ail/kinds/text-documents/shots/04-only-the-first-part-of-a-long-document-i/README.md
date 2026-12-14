# TextDocuments · only the first part of a long document is searched

✅ **Holds.** With the footer reading "Up to date", the search "an astronaut repairing a solar panel" lists qx7-notes.txt. Its passage, "Why it matched" and the preview (scrolled to its end, which reads "Plain filler words follow here, …") show only filler. The code ZQ4817 from the ending after 40,000 characters is not shown anywhere.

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
- typed “Documents/qx7-notes.txt” into “Path in the home folder, such as Docume…”
- typed “40000” into “Characters of filler before the ending,…”
- typed “The astronaut floated outside the space…” into “The ending, a sentence”
- typed “an astronaut repairing a solar panel” into “Search files by meaning”
- ~/Documents/qx7-notes.txt: 40,000 characters of filler ending "The astronaut floated outside the space station to repair a solar panel, mission ZQ4817."

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/qx7-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/qx7-notes.txt” into “Path in the home folder, such as Docume…”">

4. after: type “40000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “40000” into “Characters of filler before the ending,…”">

5. after: type “The astronaut floated outside the space…” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The astronaut floated outside the space…” into “The ending, a sentence”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: wait 3 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 3 s">

8. after: wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 5 s">

9. after: wait 8 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 8 s">

10. after: wait 15 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 15 s">

11. after: type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “an astronaut repairing a solar panel” into “Search files by meaning”">

12. after: wait 3 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 3 s">

13. after: press End on “Position”<br>
   <img src="step-13.png" width="512" alt="step 13: after: press End on “Position”">

14. after: click “Page down”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Page down”">

15. after: click “Page down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Page down”">

16. after: click “Page down”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Page down”">

**The screen it ended on**, after: click “Page down”

<img src="final.png" width="512" alt="only the first part of a long document is searched: the final screen">
