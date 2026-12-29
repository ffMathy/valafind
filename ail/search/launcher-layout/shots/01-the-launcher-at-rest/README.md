# LauncherLayout · the launcher at rest

✅ **Holds.** Opened with Ctrl+Alt+Space and nothing typed, the launcher's search box shows "Describe what you are looking for" with "Ctrl+Alt+Space" at its right end; "Best matches by meaning" heads the hint under the header; the chips All, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images sit at the bottom left with All chosen (dark blue), and "Any time" is at the bottom right; the footer reads "✓ Up to date" on the left and "↑↓ navigate  ↵ open  Ctrl+↵ show in Files  Tab preview" on the right.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the launcher at rest
Given the index is up to date
When the launcher opens with nothing typed
Then the search box shows "Describe what you are looking for" and "Ctrl+Alt+Space" at its right end
And under the header, "Best matches by meaning" heads the hint
And the kind chips "All", "Documents", "PDFs", "Spreadsheets", "Slides", "Mail", "Code", "Images" sit at the bottom left, "All" chosen, and "Any time" at the bottom right
And the footer reads "✓ Up to date" on the left and "↑↓ navigate  ↵ open  Ctrl+↵ show in Files  Tab preview" on the right
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (7)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Close”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Close”">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

4. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.5 s after click “Tap”">

5. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Tap”">

6. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1.5 s after click “Tap”">

7. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 2 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="the launcher at rest: the final screen">
