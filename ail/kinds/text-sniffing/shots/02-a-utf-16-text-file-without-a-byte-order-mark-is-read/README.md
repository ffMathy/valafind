# TextSniffing · a UTF-16 text file without a byte order mark is read

✅ **Holds.** it held when it was last performed

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a UTF-16 text file without a byte order mark is read
Given a log file written by a Windows tool in UTF-16 without a byte order mark that says "Night <other code>: the
greenhouse heater switched on because frost was coming."
When the user searches for "frost in the greenhouse"
Then the file is listed with its passage
```

**Test data**

- none: the scenario starts from the app as it opens

**Steps** (0)

The agent took no action: it judged the screen the app opened on.

**The screen it ended on**

<img src="final.png" width="480" alt="a UTF-16 text file without a byte order mark is read: the final screen">
