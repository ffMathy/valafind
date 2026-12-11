# Languages · a parent language stands in for the system's own

✅ **Holds.** After restarting Valafind with the system language de-AT and opening the launcher with Ctrl+Alt+Space, its texts are German: the placeholder "Beschreibe, wonach du suchst", "Beste Treffer nach Bedeutung", the filters "Alle", "Dokumente", "Tabellen", "Folien", "Bilder", "Beliebig", the status "Aktuell" and the hints "↑↓ navigieren" and "↵ öffnen". The layout is left to right: the settings button and search icon are on the left, the menu and close buttons on the right, and the filters start from the left with "Alle".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a parent language stands in for the system's own
Given the system's language is Austrian German ("de-AT")
When Valafind starts and its launcher opens
Then its texts are in German, laid out from left to right
```

**Test data**

- chose “Run Valafind from a terminal” in “Tool to run”
- chose “Restart Valafind (also without the mode…” in “Tool to run”
- typed “with the system language de-AT” into “How it starts: as normal, without the m…”
- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: choose “Restart Valafind (also without the mode…” in “Tool to run”<br>
   <img src="step-03.png" width="512" alt="step 3: after: choose “Restart Valafind (also without the mode…” in “Tool to run”">

4. after: type “with the system language de-AT” into “How it starts: as normal, without the m…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “with the system language de-AT” into “How it starts: as normal, without the m…”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. after: wait 3 s<br>
   <img src="step-06.png" width="512" alt="step 6: after: wait 3 s">

7. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

8. after: click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: after: click “Tap”">

**The screen it ended on**, after: wait 1.5 s

<img src="final.png" width="512" alt="a parent language stands in for the system's own: the final screen">
