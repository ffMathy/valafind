# LauncherLayout · the launcher at rest

✅ **Holds.** With the index up to date and nothing typed, the launcher at rest shows everything the scenario asks for. The search box shows the placeholder "Describe what you are looking for" with a "Ctrl+Alt+Space" pill at its right end. Under the header, "Best matches by meaning" heads the hint card ("Search your files by meaning" …). At the bottom left are the chips All, Documents, PDFs, Spreadsheets, Slides, Mail, Code and Images, with "All" chosen (dark blue, white text); "Any time" sits at the bottom right. The footer is cut through the middle by the desktop tools bar: its visible top half and the accessibility tree show a green tick and "Up to date" on the left, and "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files" and "Tab preview" on the right.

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

- nothing typed or made beyond what the steps below show

**Steps** (2)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: scroll to “Up to date”<br>
   <img src="step-01.png" width="320" alt="step 1: before: scroll to “Up to date”">

2. before: make the window 1024 × 900<br>
   <img src="step-02.png" width="320" alt="step 2: before: make the window 1024 × 900">

**The screen it ended on**

<img src="final.png" width="480" alt="the launcher at rest: the final screen">
