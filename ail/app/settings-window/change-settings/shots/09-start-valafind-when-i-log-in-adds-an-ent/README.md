# ChangeSettings · Start Valafind when I log in adds an entry that starts it at sign-in

✅ **Holds.** After turning on "Start Valafind when I log in" and saving, ~/.config/autostart held valafind.desktop, whose Exec line starts Valafind with --background. After turning it off and saving, Run 4 of the desktop tool reports "~/.config/autostart holds:" with nothing listed, so the entry is gone.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Start Valafind when I log in adds an entry that starts it at sign-in
When the user turns on "Start Valafind when I log in" and clicks "Save"
Then the desktop's autostart folder holds a Valafind entry that starts it in the background
When the user turns it off and clicks "Save"
Then the entry is gone
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Show a file of the home folder” in “Tool to run”
- typed “.config/autostart” into “Path in the home folder, such as .confi…”
- typed “.config/autostart/valafind.desktop” into “Path in the home folder, such as .confi…”

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: click “Page down”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Page down”">

4. after: click “Start Valafind when I log in”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Start Valafind when I log in”">

5. after: click “Save”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Save”">

6. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-06.png" width="512" alt="step 6: after: choose “List the home folder” in “Tool to run”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Show a file of the home folder” in “Tool to run”">

9. after: type “.config/autostart” into “Path in the home folder, such as .confi…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “.config/autostart” into “Path in the home folder, such as .confi…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. after: type “.config/autostart/valafind.desktop” into “Path in the home folder, such as .confi…”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “.config/autostart/valafind.desktop” into “Path in the home folder, such as .confi…”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: after: click “Tray icon”">

14. after: click “Index status and preferences”<br>
   <img src="step-14.png" width="512" alt="step 14: after: click “Index status and preferences”">

15. after: click “Page down”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Page down”">

16. after: click “Start Valafind when I log in”<br>
   <img src="step-16.png" width="512" alt="step 16: after: click “Start Valafind when I log in”">

17. after: click “Save”<br>
   <img src="step-17.png" width="512" alt="step 17: after: click “Save”">

18. after: type “.config/autostart” into “Path in the home folder, such as .confi…”<br>
   <img src="step-18.png" width="512" alt="step 18: after: type “.config/autostart” into “Path in the home folder, such as .confi…”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Start Valafind when I log in adds an entry that starts it at sign-in: the final screen">
