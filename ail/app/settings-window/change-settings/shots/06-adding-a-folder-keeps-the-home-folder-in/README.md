# ChangeSettings · adding a folder keeps the home folder in the list

✅ **Holds.** The fresh install's card listed "Your home folder" with "Remove". After "Add folder…" and choosing ~/Projects, the card listed both "Your home folder" and the Projects folder, each with "Remove". After clicking the first "Remove" and then the one left, the card shows only "Your home folder (/home/user/valafind/.ail/desktop/2/state/home)" again, with no "Remove".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: adding a folder keeps the home folder in the list
Given a fresh install, whose folders card lists "Your home folder" with "Remove"
When the user clicks "Add folder…" and chooses a folder in the home folder
Then the card lists "Your home folder" and that folder, each with "Remove"
When the user clicks the first "Remove", then the "Remove" left
Then the card shows "Your home folder" again, as the default with no "Remove"
```

**Test data**

- typed “Projects/notes.txt” into “Path in the home folder, such as Docume…”
- typed “Project notes” into “Contents”
- a folder ~/Projects in the home folder, holding notes.txt with the text "Project notes", chosen in the Add folder… dialog

**Steps** (11)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: type “Projects/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Projects/notes.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Project notes” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Project notes” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: click “Add folder…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Add folder…”">

8. after: click “Home”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Home”">

9. after: click “Projects”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Projects”">

10. after: click “Select”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Select”">

11. after: click “Remove”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Remove”">

**The screen it ended on**, after: click “Remove”

<img src="final.png" width="512" alt="adding a folder keeps the home folder in the list: the final screen">
