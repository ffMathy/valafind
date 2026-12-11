# TextSniffing · a text file without an extension is read

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a text file without an extension is read
Given a file "<code>-CHANGELOG" without an extension that says "Release <other code>: fixed the crash when the
printer ran out of paper during a long print job."
When the user searches for "the printer ran out of paper"
Then the file is listed with its passage
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="480" alt="a text file without an extension is read: the final screen">
