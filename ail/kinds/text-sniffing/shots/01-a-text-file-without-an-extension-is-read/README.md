# TextSniffing · a text file without an extension is read

✅ **Holds.** Searching "the printer ran out of paper" lists zq74-CHANGELOG (~/Documents, match 0.69) with its passage "Release rk58: fixed the crash when the printer ran out of paper during a long print job." in the result row and under "Why it matched". Its details show "FILE · 89 B".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file without an extension is read
Given a file "<code>-CHANGELOG" without an extension that says "Release <other code>: fixed the crash when the
printer ran out of paper during a long print job."
When the user searches for "the printer ran out of paper"
Then the file is listed with its passage
```

**Test data**

- typed “Documents/zq74-CHANGELOG” into “Path in the home folder, such as Docume…”
- typed “Release rk58: fixed the crash when the …” into “Contents”
- typed “the printer ran out of paper” into “Search files by meaning”
- a file ~/Documents/zq74-CHANGELOG with no extension, saying "Release rk58: fixed the crash when the printer ran out of paper during a long print job."

**Steps** (9)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “Documents/zq74-CHANGELOG” into “Path in the home folder, such as Docume…”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “Documents/zq74-CHANGELOG” into “Path in the home folder, such as Docume…”">

2. before: type “Release rk58: fixed the crash when the …” into “Contents”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Release rk58: fixed the crash when the …” into “Contents”">

3. before: click “Run tool”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Run tool”">

4. before: type “the printer ran out of paper” into “Search files by meaning”<br>
   <img src="step-04.png" width="320" alt="step 4: before: type “the printer ran out of paper” into “Search files by meaning”">

5. before: wait 3 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 3 s">

6. 👁 watched, 1.5 s after wait 3 s<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.5 s after wait 3 s">

7. 👁 watched, 3 s after wait 3 s<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 3 s after wait 3 s">

8. 👁 watched, 4.5 s after wait 3 s<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 4.5 s after wait 3 s">

9. 👁 watched, 6 s after wait 3 s<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 6 s after wait 3 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a text file without an extension is read: the final screen">
