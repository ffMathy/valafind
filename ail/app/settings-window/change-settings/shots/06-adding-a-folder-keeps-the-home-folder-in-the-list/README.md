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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Tray icon”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Tray icon”">

2. before: click “Add folder…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Add folder…”">

3. before: wait 1.5 s<br>
   <img src="step-03.png" width="320" alt="step 3: before: wait 1.5 s">

4. before: click “Close”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Close”">

5. before: click “Add folder…”<br>
   <img src="step-05.png" width="320" alt="step 5: before: click “Add folder…”">

6. before: wait 2 s<br>
   <img src="step-06.png" width="320" alt="step 6: before: wait 2 s">

7. before: click “Desktop”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Desktop”">

8. before: type “Projects/notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “Projects/notes.txt” into “Path in the home folder, such as Docume…”">

9. before: click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Run tool”">

10. before: type “Research”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Research”">

11. before: click “Projects”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Projects”">

12. before: click “Create”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Create”">

13. before: click “Select”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Select”">

14. before: click “Create Folder”<br>
   <img src="step-14.png" width="320" alt="step 14: before: click “Create Folder”">

15. before: click “Select”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Select”">

16. before: press Escape<br>
   <img src="step-16.png" width="320" alt="step 16: before: press Escape">

17. before: click “Select”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Select”">

18. before: wait 2 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 2 s">

19. before: click “Home”<br>
   <img src="step-19.png" width="320" alt="step 19: before: click “Home”">

20. before: click “Home”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Home”">

21. before: click “Select”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Select”">

22. before: wait 1.5 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 1.5 s">

23. before: click “Remove”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Remove”">

**The screen it ended on**

<img src="final.png" width="480" alt="adding a folder keeps the home folder in the list: the final screen">
