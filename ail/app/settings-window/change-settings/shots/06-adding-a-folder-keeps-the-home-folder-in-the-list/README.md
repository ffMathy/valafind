# ChangeSettings · adding a folder keeps the home folder in the list

❌ **Does not hold.** not decided after 30 actions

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
- typed “Research”

**Steps** (23)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Add folder…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Add folder…”">

4. after: wait 1.5 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 1.5 s">

5. after: click “Close”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Close”">

6. after: click “Add folder…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Add folder…”">

7. after: wait 2 s<br>
   <img src="step-07.png" width="512" alt="step 7: after: wait 2 s">

8. after: click “Desktop”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Desktop”">

9. after: type “Projects/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Projects/notes.txt” into “Path in the home folder, such as Docume…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “Research”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Research”">

12. after: click “Projects”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Projects”">

13. after: click “Create”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Create”">

14. after: click “Select”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Select”">

15. after: click “Create Folder”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Create Folder”">

16. after: click “Select”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Select”">

17. after: press Escape<br>
   <img src="step-17.png" width="512" alt="step 17: after: press Escape">

18. after: click “Select”<br>
   <img src="step-18.png" width="512" alt="step 18: after: click “Select”">

19. after: wait 2 s<br>
   <img src="step-19.png" width="512" alt="step 19: after: wait 2 s">

20. after: click “Home”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Home”">

21. after: click “Home”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Home”">

22. after: click “Select”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Select”">

23. after: wait 1.5 s<br>
   <img src="step-23.png" width="512" alt="step 23: after: wait 1.5 s">

**The screen it ended on**, after: click “Remove”

<img src="final.png" width="512" alt="adding a folder keeps the home folder in the list: the final screen">
