# OpenLauncher · it appears centred across the screen, near the top

✅ **Holds.** After Ctrl+Alt+Space the launcher appears from about x=122 to x=902 on the 1024-wide screen, with equal margins of about 122 px, so it is centred from left to right. Its top is at about y=116 on a desktop about 640 high, where a fifth is about 128. It is slightly higher because its bottom, at about y=619, rests exactly on the top of the panel, and it would not fit above the panel at 128.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: it appears centred across the screen, near the top
When the user presses Ctrl+Alt+Space
Then the launcher is centred from left to right on the screen with the pointer
And its top is at about a fifth of the screen's height, or higher when it would not fit
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (2)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

**The screen it ended on**, after: press Control+Alt+Space

<img src="final.png" width="512" alt="it appears centred across the screen, near the top: the final screen">
