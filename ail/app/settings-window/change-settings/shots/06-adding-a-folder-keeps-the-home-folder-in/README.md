# ChangeSettings · adding a folder keeps the home folder in the list

✅ **Holds.** Adding home/Projects listed both "Your home folder" and Projects, each with "Remove". After removing the first one and then the one left, the Indexed folders card shows "Your home folder (/home/user/valafind/.ail/desktop/3/state/home)" again as the default, with no "Remove" button.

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

- typed “Projects” into “Text field of dotnet”
- a folder "Projects" made in the home folder through the folder picker and added to the indexed folders

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Add folder…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Add folder…”">

4. after: click “Home”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Home”">

5. after: click “Create Folder”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Create Folder”">

6. after: type “Projects” into “Text field of dotnet”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Projects” into “Text field of dotnet”">

7. after: click “Create”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Create”">

8. after: click “Select”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Select”">

9. after: click “Remove”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Remove”">

**The screen it ended on**, after: click “Remove”

<img src="final.png" width="512" alt="adding a folder keeps the home folder in the list: the final screen">
