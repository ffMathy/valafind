# ChangeSettings · Esc forgets a changed limit

✅ **Holds.** Maximum CPU was moved two steps up to 40%, and pressing Esc closed the settings window. After reopening the settings from the launcher, Maximum CPU reads "30%" and its slider is at 30.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Esc forgets a changed limit
When the user moves Maximum CPU two steps up, to 40%, and presses Esc
Then the window closes
And when the settings open again, Maximum CPU reads 30%
```

**Test data**

- Maximum CPU moved from 30% to 40% in the settings window, not saved

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: click “Index status and preferences”<br>
   <img src="step-02.png" width="512" alt="step 2: after: click “Index status and preferences”">

3. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-03.png" width="512" alt="step 3: after: press ArrowRight on “Maximum CPU percent”">

4. after: wait 1 s<br>
   <img src="step-04.png" width="512" alt="step 4: after: wait 1 s">

5. 👁 watched, 0.5 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 0.5 s after press ArrowRight on “Maximum CPU percent”">

6. 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 1 s after press ArrowRight on “Maximum CPU percent”">

7. 👁 watched, press Escape on “Maximum CPU percent”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, press Escape on “Maximum CPU percent”">

8. 👁 watched, 0.5 s after press Escape on “Maximum CPU percent”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.5 s after press Escape on “Maximum CPU percent”">

9. 👁 watched, 1 s after press Escape on “Maximum CPU percent”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1 s after press Escape on “Maximum CPU percent”">

10. 👁 watched, click “Tray icon”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Tray icon”">

11. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Tray icon”">

12. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Tray icon”">

13. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Tray icon”">

14. 👁 watched, 2 s after click “Tray icon”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after click “Tray icon”">

15. after: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-15.png" width="512" alt="step 15: after: press ArrowRight on “Maximum CPU percent”">

16. 👁 watched, 1.1 s after click “Index status and preferences”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Index status and preferences”">

17. 👁 watched, 2 s after click “Index status and preferences”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Index status and preferences”">

18. 👁 watched, 3 s after click “Index status and preferences”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after click “Index status and preferences”">

**The screen it ended on**, after: click “Index status and preferences”

<img src="final.png" width="512" alt="Esc forgets a changed limit: the final screen">
