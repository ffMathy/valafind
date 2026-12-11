# ChangeSettings · adding a folder keeps the home folder in the list

✅ **Holds.** Given: after a first-start restart, the folders card listed "Your home folder" with "Remove". I then added Projects through "Add folder…" &gt; Home &gt; Projects &gt; Select, and the card listed "Your home folder" and Projects, each with "Remove". After clicking the first "Remove", then the one left, the card shows only "Your home folder (/home/user/valafind/.ail/desktop/3/state/home)" with no "Remove". It sits above the default note "Only the folders listed here are indexed — by default your home folder."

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

- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “as on its first start” into “How it starts: as normal, without the m…”
- typed “Projects” into “Text field of dotnet”
- a folder "Projects" made in the home folder through the folder chooser's Create Folder
- Valafind restarted as on its first start, with an empty data folder

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

3. after: type “as on its first start” into “How it starts: as normal, without the m…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “as on its first start” into “How it starts: as normal, without the m…”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: wait 3 s<br>
   <img src="step-05.png" width="512" alt="step 5: after: wait 3 s">

6. after: click “Tray icon”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tray icon”">

7. after: click “Index status and preferences”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Index status and preferences”">

8. after: click “Add folder…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Add folder…”">

9. after: click “Home”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Home”">

10. after: click “Desktop”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Desktop”">

11. after: click “Create Folder”<br>
   <img src="step-11.png" width="512" alt="step 11: after: click “Create Folder”">

12. after: type “Projects” into “Text field of dotnet”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “Projects” into “Text field of dotnet”">

13. after: click “Create”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Create”">

14. after: click “Select”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Select”">

15. after: click “Remove”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Remove”">

16. after: click “Remove”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Remove”">

17. after: click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Run tool”">

18. after: wait 3 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 3 s">

19. after: click “Index status and preferences”<br>
   <img src="step-19.png" width="512" alt="step 19: after: click “Index status and preferences”">

20. after: click “Add folder…”<br>
   <img src="step-20.png" width="512" alt="step 20: after: click “Add folder…”">

21. after: click “Home”<br>
   <img src="step-21.png" width="512" alt="step 21: after: click “Home”">

22. after: click “Projects”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Projects”">

23. after: click “Select”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Select”">

24. after: click “Remove”<br>
   <img src="step-24.png" width="512" alt="step 24: after: click “Remove”">

**The screen it ended on**, after: click “Remove”

<img src="final.png" width="512" alt="adding a folder keeps the home folder in the list: the final screen">
