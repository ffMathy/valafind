# LauncherKeys · the arrows and Tab never reach the search box

✅ **Holds.** After Up, Down and Tab, the search box "Search files by meaning" still reads "travel budget" and still has its blue focus ring, so it kept the keyboard. There were 0 results, but this scenario only checks the box.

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

**Steps** (3)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: type “travel budget” into “Search files by meaning”<br>
   <img src="step-01.png" width="320" alt="step 1: before: type “travel budget” into “Search files by meaning”">

2. before: press End on “Search files by meaning”<br>
   <img src="step-02.png" width="320" alt="step 2: before: press End on “Search files by meaning”">

3. before: press Tab on “Search files by meaning”<br>
   <img src="step-03.png" width="320" alt="step 3: before: press Tab on “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="the arrows and Tab never reach the search box: the final screen">
