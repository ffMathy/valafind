# CommandLine · without a display Valafind says so and ends

✅ **Holds.** Started with display "none" (no graphical session, no copy running there), Valafind ended with "exit code 1". It first logged "crit: Valafind.App.Program[16] Valafind could not start its user interface System.Exception: XOpenDisplay failed at Avalonia.X11...", with the stack trace. Then it wrote "Valafind could not start its user interface (no graphical session?): XOpenDisplay failed" and "Details are in the log folder: /tmp/tmp.VX5LFQdKpq/logs".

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
- typed “none” into “Display: leave empty for this desktop, …”

**Steps** (4)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: type “none” into “Display: leave empty for this desktop, …”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “none” into “Display: leave empty for this desktop, …”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

**The screen it ended on**, after: wait 3 s

<img src="final.png" width="512" alt="without a display Valafind says so and ends: the final screen">
