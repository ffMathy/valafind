# ChangeSettings · a shortcut that cannot be used keeps the window open with the reason

✅ **Holds.** After pressing Ctrl+Escape in the shortcut box and clicking "Save", the settings window stayed open and says "Escape cannot be used as a global shortcut key." Pressing Ctrl+Alt+Space then opened the launcher, which is now in front with its hint still naming Ctrl+Alt+Space, while the settings window is still open behind it.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a shortcut that cannot be used keeps the window open with the reason
When the user presses Ctrl+Escape in the shortcut box and clicks "Save"
Then the window stays open and says "Escape cannot be used as a global shortcut key."
And Ctrl+Alt+Space still opens the launcher
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: press Control+Escape on “Global shortcut”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press Control+Escape on “Global shortcut”">

4. after: press Control+Alt+Space<br>
   <img src="step-04.png" width="512" alt="step 4: after: press Control+Alt+Space">

5. after: click “Index status and preferences”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Index status and preferences”">

6. after: click “Global shortcut”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Global shortcut”">

7. after: press Control+Escape on “Global shortcut”<br>
   <img src="step-07.png" width="512" alt="step 7: after: press Control+Escape on “Global shortcut”">

8. after: click “Save”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Save”">

**The screen it ended on**, after: press Control+Alt+Space

<img src="final.png" width="512" alt="a shortcut that cannot be used keeps the window open with the reason: the final screen">
