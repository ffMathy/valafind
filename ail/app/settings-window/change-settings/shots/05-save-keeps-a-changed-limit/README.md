# ChangeSettings · Save keeps a changed limit

✅ **Holds.** After saving Maximum disk busy at 35% and reopening the settings, it reads "35%" (slider value 35). The path differed from the When: an earlier Save stored 40%, and I stepped down one to 35% before the final Save.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Save keeps a changed limit
When the user moves Maximum disk busy two steps up, to 35%, and clicks "Save"
Then when the settings open again, Maximum disk busy reads 35%
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”
- Maximum disk busy saved at 35% (an earlier save had stored 40%, which also persisted)

**Steps** (24)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: click “Maximum disk busy percent”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Maximum disk busy percent”">

3. before: press ArrowRight on “Maximum disk busy percent”<br>
   <img src="step-03.png" width="320" alt="step 3: before: press ArrowRight on “Maximum disk busy percent”">

4. before: click “Cancel”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Cancel”">

5. before: wait 1 s<br>
   <img src="step-05.png" width="320" alt="step 5: before: wait 1 s">

6. before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-06.png" width="320" alt="step 6: before: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

7. before: click “Tap”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Tap”">

8. before: wait 1.5 s<br>
   <img src="step-08.png" width="320" alt="step 8: before: wait 1.5 s">

9. before: click “Index status and preferences”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Index status and preferences”">

10. before: wait 1.5 s<br>
   <img src="step-10.png" width="320" alt="step 10: before: wait 1.5 s">

11. before: press ArrowUp on “Maximum disk busy percent”<br>
   <img src="step-11.png" width="320" alt="step 11: before: press ArrowUp on “Maximum disk busy percent”">

12. before: press ArrowUp on “Maximum disk busy percent”<br>
   <img src="step-12.png" width="320" alt="step 12: before: press ArrowUp on “Maximum disk busy percent”">

13. before: click “Save”<br>
   <img src="step-13.png" width="320" alt="step 13: before: click “Save”">

14. before: wait 1.5 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1.5 s">

15. before: click “Tap”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Tap”">

16. before: wait 1.5 s<br>
   <img src="step-16.png" width="320" alt="step 16: before: wait 1.5 s">

17. before: click “Index status and preferences”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Index status and preferences”">

18. before: wait 1.5 s<br>
   <img src="step-18.png" width="320" alt="step 18: before: wait 1.5 s">

19. before: wait 1 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1 s">

20. before: wait 1.5 s<br>
   <img src="step-20.png" width="320" alt="step 20: before: wait 1.5 s">

21. before: click “Tap”<br>
   <img src="step-21.png" width="320" alt="step 21: before: click “Tap”">

22. before: wait 1.5 s<br>
   <img src="step-22.png" width="320" alt="step 22: before: wait 1.5 s">

23. before: click “Index status and preferences”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Index status and preferences”">

24. before: wait 1.5 s<br>
   <img src="step-24.png" width="320" alt="step 24: before: wait 1.5 s">

**The screen it ended on**

<img src="final.png" width="480" alt="Save keeps a changed limit: the final screen">
