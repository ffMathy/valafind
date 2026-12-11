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

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Tray icon”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Tray icon”">

2. before: click “Page down”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Page down”">

3. before: click “Global shortcut”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Global shortcut”">

4. before: scroll to “Save”<br>
   <img src="step-04.png" width="320" alt="step 4: before: scroll to “Save”">

5. before: scroll to “Pause indexing on battery power”<br>
   <img src="step-05.png" width="320" alt="step 5: before: scroll to “Pause indexing on battery power”">

6. before: choose “256” in “Embedding dimensions”<br>
   <img src="step-06.png" width="320" alt="step 6: before: choose “256” in “Embedding dimensions”">

7. before: click “256”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “256”">

**The screen it ended on**

<img src="final.png" width="480" alt="choosing other dimensions warns that every file is indexed again: the final screen">
