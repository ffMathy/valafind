# ChangeSettings · Reset puts the default shortcut back

✅ **Holds.** After tapping Ctrl+Alt+K, the shortcut box showed "Ctrl+Alt+K". After clicking "Reset", the box reads "Ctrl+Alt+Space" again on screen and in the tree, next to "Default: Ctrl+Alt+Space".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Reset puts the default shortcut back
Given the user pressed Ctrl+Alt+K in the shortcut box
When the user clicks "Reset"
Then the box reads "Ctrl+Alt+Space" again
```

**Test data**

- typed “ctrl+alt+k” into “Keys to hold, such as ctrl+v”

**Steps** (16)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: press Control+Alt+K on “Global shortcut”<br>
   <img src="step-02.png" width="320" alt="step 2: before: press Control+Alt+K on “Global shortcut”">

3. before: click “Global shortcut”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Global shortcut”">

4. before: click “Reset”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Reset”">

5. before: wait 1 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 1 s">

6. before: click “Global shortcut”<br>
   <img src="step-06.png" width="320" alt="step 6: before: click “Global shortcut”">

7. before: press Control+Alt+K on “Global shortcut”<br>
   <img src="step-07.png" width="320" alt="step 7: before: press Control+Alt+K on “Global shortcut”">

8. before: type “ctrl+alt+k” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-08.png" width="320" alt="step 8: before: type “ctrl+alt+k” into “Keys to hold, such as ctrl+v”">

9. before: click “Global shortcut”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Global shortcut”">

10. before: click “Tap”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Tap”">

11. before: click “Reset”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Reset”">

12. before: wait 1.5 s<br>
   <img src="step-12.png" width="320" alt="step 12: before: wait 1.5 s">

13. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 0.5 s after wait 1.5 s">

14. 👁 watched, 1 s after wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1 s after wait 1.5 s">

15. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 1.5 s after wait 1.5 s">

16. 👁 watched, 2 s after wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2 s after wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Reset puts the default shortcut back: the final screen">
