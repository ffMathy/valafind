# NameOnly · an old Word file is found by its name only

✅ **Holds.** After searching "board meeting minutes", Valafind shows "1 result": the row "minutes-of-the-board-meeting-QV73.doc" (~/Documents, match 0.77), with the same file selected in the right-hand panel ("DOC · 51 B · Modified Today 12:25"). Neither the row nor the panel shows an excerpt or preview, and "ZWK84" appears nowhere in Valafind's window or its accessibility tree. It appears only in the Desktop tools Contents field, which is outside the app. The result row's tree has a stray paragraph "HighlightedTextBlock" that isn't visible on screen, but it is not the file's content.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: an old Word file is found by its name only
Given a file "minutes-of-the-board-meeting-<code>.doc" that holds the text "The elephant parade <other code>
passed the castle gates."
When the user searches for "board meeting minutes"
Then the file is listed
And the other code is not shown anywhere
```

**Test data**

- typed “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”
- typed “The elephant parade ZWK84 passed the ca…” into “Contents”
- typed “board meeting minutes” into “Search files by meaning”
- typed “board meeting minutes ” into “Search files by meaning”
- a text file ~/Documents/minutes-of-the-board-meeting-QV73.doc holding "The elephant parade ZWK84 passed the castle gates."

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/minutes-of-the-board-meeting-…” into “Path in the home folder, such as Docume…”">

3. after: type “The elephant parade ZWK84 passed the ca…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “The elephant parade ZWK84 passed the ca…” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “board meeting minutes” into “Search files by meaning”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: wait 8 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 8 s">

8. 👁 watched, 1.1 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.1 s after type “board meeting minutes” into “Search files by meaning”">

9. 👁 watched, 2.1 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after type “board meeting minutes” into “Search files by meaning”">

10. 👁 watched, 3.1 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 3.1 s after type “board meeting minutes” into “Search files by meaning”">

11. 👁 watched, 4.1 s after type “board meeting minutes” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 4.1 s after type “board meeting minutes” into “Search files by meaning”">

**The screen it ended on**, after: type “board meeting minutes” into “Search files by meaning”

<img src="final.png" width="512" alt="an old Word file is found by its name only: the final screen">
