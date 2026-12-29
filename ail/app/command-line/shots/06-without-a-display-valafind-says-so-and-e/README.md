# CommandLine · without a display Valafind says so and ends

✅ **Holds.** Started with no display and no copy running, Valafind ended with exit code 1. It printed "Valafind could not start its user interface (no graphical session?): XOpenDisplay failed" and then "Details are in the log folder: /tmp/tmp.L8NfnpPUlq/logs". Before those lines the console shows the same error logged as "crit: Valafind.App.Program[16] Valafind could not start its user interface", with the System.Exception and its stack trace.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: without a display Valafind says so and ends
Given no graphical session (no DISPLAY and no WAYLAND_DISPLAY) and no copy running
When the user starts Valafind
Then it writes "Valafind could not start its user interface (no graphical session?)" with the reason
And where the log folder is, and ends with exit code 1
And before those lines the same error is logged, with its technical details, as the log writes to the console too
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- typed “--quit” into “Options, such as --toggle”
- typed “none” into “Display: leave empty for this desktop, …”
- the running copy of Valafind was ended first with --quit (exit code 0)
- a terminal start of Valafind with no options and the display set to none

**Steps** (6)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: type “--quit” into “Options, such as --toggle”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “--quit” into “Options, such as --toggle”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “” into “Options, such as --toggle”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “” into “Options, such as --toggle”">

6. after: type “none” into “Display: leave empty for this desktop, …”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “none” into “Display: leave empty for this desktop, …”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="without a display Valafind says so and ends: the final screen">
