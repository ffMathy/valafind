# LauncherLayout · the launcher at rest

✅ **Holds.** Every Then holds on the launcher as it opened, with nothing typed: the search box shows the placeholder "Describe what you are looking for" with a grey "Ctrl+Alt+Space" pill at its right end. Under the header, "Best matches by meaning" heads the hint card ("Search your files by meaning"). The chips All, Documents, PDFs, Spreadsheets, Slides, Mail, Code, Images sit at the bottom left, with "All" dark blue (chosen), and "Any time" with a chevron is at the bottom right. The footer shows a green tick and "Up to date" on the left, and "↑↓ navigate  ↵ open  Ctrl+↵ show in Files  Tab preview" on the right.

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

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="512" alt="the launcher at rest: the final screen">
