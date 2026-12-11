# TextDocuments · only the first part of a long document is searched

✅ **Holds.** After indexing finished (footer "Up to date"), searching "an astronaut repairing a solar panel" lists qrv-0193.txt (0.56). Its passage in the list and under "Why it matched" is only "Plain filler words follow here…", and the preview is filler cut off with "…". The ending's code ZX4471 appears nowhere in the launcher.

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
- typed “Documents/qrv-0193.txt” into “Path in the home folder, such as Docume…”
- typed “40000” into “Characters of filler before the ending,…”
- typed “The astronaut floated outside the space…” into “The ending, a sentence”
- typed “an astronaut repairing a solar panel” into “Search files by meaning”
- ~/Documents/qrv-0193.txt: 40,000 characters of filler ending "The astronaut floated outside the space station to repair a solar panel, mission ZX4471." (40,090 characters)

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save a long text file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save a long text file” in “Tool to run”">

3. after: type “Documents/qrv-0193.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Documents/qrv-0193.txt” into “Path in the home folder, such as Docume…”">

4. after: type “40000” into “Characters of filler before the ending,…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “40000” into “Characters of filler before the ending,…”">

5. after: type “The astronaut floated outside the space…” into “The ending, a sentence”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “The astronaut floated outside the space…” into “The ending, a sentence”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Run tool”">

8. 👁 watched, wait 5 s<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, wait 5 s">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: after: wait 5 s">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

12. after: wait 10 s<br>
   <img src="step-12.png" width="512" alt="step 12: after: wait 10 s">

13. after: wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 15 s">

14. 👁 watched, 1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

15. 👁 watched, 2 s after type “an astronaut repairing a solar panel” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after type “an astronaut repairing a solar panel” into “Search files by meaning”">

16. 👁 watched, press End<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, press End">

**The screen it ended on**, after: type “an astronaut repairing a solar panel” into “Search files by meaning”

<img src="final.png" width="512" alt="only the first part of a long document is searched: the final screen">
