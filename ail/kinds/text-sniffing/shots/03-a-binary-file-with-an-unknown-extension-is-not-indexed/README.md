# TextSniffing · a binary file with an unknown extension is not indexed

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a binary file with an unknown extension is not indexed
Given a file "sailing-logbook-<code>.bin" of random bytes, and then a text file "sailing-notes-<code>.txt"
When the user searches for "sailing logbook" until the text file is listed
Then "sailing-logbook-<code>.bin" is not listed
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="480" alt="a binary file with an unknown extension is not indexed: the final screen">
