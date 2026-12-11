# ChangeSettings · choosing other dimensions warns that every file is indexed again

✅ **Holds.** After choosing 256, the Embedding dimensions box reads "256" and the warning "Changing the dimensions re-indexes all files." appears below it in the Embedding model card.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing other dimensions warns that every file is indexed again
When the user chooses 256 as the dimensions
Then "Changing the dimensions re-indexes all files." appears
```

**Test data**

- chose “256” in “Embedding dimensions”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Tray icon”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Tray icon”">

3. after: click “Page down”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Page down”">

4. after: click “Global shortcut”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Global shortcut”">

5. after: scroll to “Save”<br>
   <img src="step-05.png" width="512" alt="step 5: after: scroll to “Save”">

6. after: scroll to “Pause indexing on battery power”<br>
   <img src="step-06.png" width="512" alt="step 6: after: scroll to “Pause indexing on battery power”">

7. after: choose “256” in “Embedding dimensions”<br>
   <img src="step-07.png" width="512" alt="step 7: after: choose “256” in “Embedding dimensions”">

**The screen it ended on**, after: click “256”

<img src="final.png" width="512" alt="choosing other dimensions warns that every file is indexed again: the final screen">
