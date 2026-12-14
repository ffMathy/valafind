# LauncherLayout · the notice goes once every file is searchable

✅ **Holds.** I asked "notes about the workshop" again after clearing the box and letting indexing finish. The screen shows "Best matches by meaning" over 10 results with no yellow "Indexing isn’t finished yet…" notice under the header, and the footer reads "✓ Up to date" on the left. Earlier, while indexing was running, the notice had shown at 66% over the results of the same question.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the notice goes once every file is searchable
Given a handful of new files (such as 10 notes) are being indexed, and the notice is shown over the results of a
question
When the user clears the question, indexing finishes (while a question stands in the box it holds back), and
the user asks again
Then the notice is gone, and the footer reads "✓ Up to date"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “10” into “How many, such as 200”
- typed “notes about the workshop” into “Search files by meaning”
- 10 notes saved in ~/Notes with the desktop tool (note-1.txt … note-10.txt), indexed while the question "notes about the workshop" was asked

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “10” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “10” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “notes about the workshop” into “Search files by meaning”">

7. after: wait 1.5 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 1.5 s">

8. after: type “” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “” into “Search files by meaning”">

9. after: press Control+a on “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: after: press Control+a on “Search files by meaning”">

10. after: press Backspace on “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: after: press Backspace on “Search files by meaning”">

11. after: wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: after: wait 5 s">

**The screen it ended on**, after: type “notes about the workshop” into “Search files by meaning”

<img src="final.png" width="512" alt="the notice goes once every file is searchable: the final screen">
