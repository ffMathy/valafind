# Languages · a parent language stands in for the system's own

✅ **Holds.** After restarting with system language de-AT (status: "restarting Valafind LANG=de_AT.UTF-8 LANGUAGE=de LC_ALL=de_AT.UTF-8"), the launcher opened from the tray is in German: the placeholder reads "Beschreibe, wonach du suchst", the heading reads "Beste Treffer nach Bedeutung", the buttons are "Schließen" and "Hauptmenü", and the filters are "Alle, Dokumente, PDFs, Tabellen…". It is laid out left to right: the settings button is at the far left, the search icon and placeholder are on the left of the field with the shortcut badge on its right, the menu and close buttons are on the right, and the filters start from the left with "Alle".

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
- typed “LANG=de_AT.UTF-8 LANGUAGE=de_AT LC_ALL=…” into “Options, such as --toggle”
- chose “Restart Valafind” in “Tool to run”
- typed “with the system language de-AT” into “How it starts: as normal, without the m…”

**Steps** (9)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Run Valafind from a terminal” in “Tool to run”">

3. after: type “LANG=de_AT.UTF-8 LANGUAGE=de_AT LC_ALL=…” into “Options, such as --toggle”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “LANG=de_AT.UTF-8 LANGUAGE=de_AT LC_ALL=…” into “Options, such as --toggle”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-05.png" width="512" alt="step 5: after: choose “Restart Valafind” in “Tool to run”">

6. after: type “with the system language de-AT” into “How it starts: as normal, without the m…”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “with the system language de-AT” into “How it starts: as normal, without the m…”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 3 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 3 s">

9. after: click “Tray icon”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Tray icon”">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="a parent language stands in for the system's own: the final screen">
