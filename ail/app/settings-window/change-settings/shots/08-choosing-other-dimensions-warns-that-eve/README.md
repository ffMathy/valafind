# ChangeSettings · choosing other dimensions warns that every file is indexed again

✅ **Holds.** After choosing 256 in the Dimensions box (it was 768, with no warning shown), the box reads "256" and the warning "Changing the dimensions re-indexes all files." appears beneath it in the Embedding model card.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: choosing other dimensions warns that every file is indexed again
When the user chooses 256 as the dimensions
Then "Changing the dimensions re-indexes all files." appears
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (5)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Main menu”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Main menu”">

3. after: click “Preferences”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Preferences”">

4. after: click “Page down”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Page down”">

5. after: click “Embedding dimensions”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Embedding dimensions”">

**The screen it ended on**, after: click “256”

<img src="final.png" width="512" alt="choosing other dimensions warns that every file is indexed again: the final screen">
