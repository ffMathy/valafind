# TextSniffing · a text file without an extension is read

✅ **Holds.** Searching "the printer ran out of paper" lists k7q2-CHANGELOG (~/Documents, 1 result) with the passage "Release m3x8: fixed the crash when the printer ran out of paper during a long print job.", with "out of paper during a long print job" highlighted. The details show "FILE · 89 B".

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

- typed “Documents/k7q2-CHANGELOG” into “Path in the home folder, such as Docume…”
- typed “Release m3x8: fixed the crash when the …” into “Contents”
- typed “the printer ran out of paper” into “Search files by meaning”
- a text file ~/Documents/k7q2-CHANGELOG without an extension, saying "Release m3x8: fixed the crash when the printer ran out of paper during a long print job."

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/k7q2-CHANGELOG” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/k7q2-CHANGELOG” into “Path in the home folder, such as Docume…”">

3. after: type “Release m3x8: fixed the crash when the …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Release m3x8: fixed the crash when the …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “the printer ran out of paper” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “the printer ran out of paper” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. 👁 watched, 1.6 s after type “the printer ran out of paper” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.6 s after type “the printer ran out of paper” into “Search files by meaning”">

8. 👁 watched, 3.1 s after type “the printer ran out of paper” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 3.1 s after type “the printer ran out of paper” into “Search files by meaning”">

9. 👁 watched, 4.6 s after type “the printer ran out of paper” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 4.6 s after type “the printer ran out of paper” into “Search files by meaning”">

10. 👁 watched, 6.1 s after type “the printer ran out of paper” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 6.1 s after type “the printer ran out of paper” into “Search files by meaning”">

**The screen it ended on**, after: type “the printer ran out of paper” into “Search files by meaning”

<img src="final.png" width="512" alt="a text file without an extension is read: the final screen">
