# LauncherKeys · the arrows and Tab never reach the search box

✅ **Holds.** After pressing Up, Down and Tab in the search box, the textbox "Search files by meaning" still reads "travel budget". It still shows its blue focus ring with the caret at the end of "budget", so the keys never reached the question and the search box keeps the keyboard.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the arrows and Tab never reach the search box
Given the question "travel budget" with the caret at its end
When the user presses Up, Down and Tab
Then the question is still "travel budget" and the search box keeps the keyboard
```

**Test data**

- typed “travel budget” into “Search files by meaning”

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “travel budget” into “Search files by meaning”">

**The screen it ended on**, after: press Tab on “Search files by meaning”

<img src="final.png" width="512" alt="the arrows and Tab never reach the search box: the final screen">
