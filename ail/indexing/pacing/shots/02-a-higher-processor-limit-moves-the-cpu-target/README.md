# Pacing · a higher processor limit moves the CPU target

❌ **Does not hold.** not decided after 30 actions

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a higher processor limit moves the CPU target
Given the user opened Settings, moved "Maximum CPU" from 30 % to 50 % (the arrow keys move it 5 % a press, so
four presses of the right arrow, and no more) and pressed Save
When the user then saves 300 new notes, so indexing is under way and the launcher shows the index panel
And, while they are indexed, points at the CPU meter in the index panel (the progress bar "CPU", beside its label)
Then a tooltip reads "Target 45%"
```

**Test data**

- nothing typed or made beyond what the steps below show

**Steps** (19)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Index status and preferences”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Index status and preferences”">

2. before: click “Preferences”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Preferences”">

3. before: click “Index status and preferences”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Index status and preferences”">

4. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-04.png" width="320" alt="step 4: before: press ArrowRight on “Maximum CPU percent”">

5. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-05.png" width="320" alt="step 5: before: press ArrowRight on “Maximum CPU percent”">

6. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-06.png" width="320" alt="step 6: before: press ArrowRight on “Maximum CPU percent”">

7. before: click “Save”<br>
   <img src="step-07.png" width="320" alt="step 7: before: click “Save”">

8. before: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-08.png" width="320" alt="step 8: before: press ArrowLeft on “Maximum CPU percent”">

9. before: wait 1 s<br>
   <img src="step-09.png" width="320" alt="step 9: before: wait 1 s">

10. before: click “Index status and preferences”<br>
   <img src="step-10.png" width="320" alt="step 10: before: click “Index status and preferences”">

11. before: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-11.png" width="320" alt="step 11: before: press ArrowLeft on “Maximum CPU percent”">

12. before: click “Save”<br>
   <img src="step-12.png" width="320" alt="step 12: before: click “Save”">

13. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-13.png" width="320" alt="step 13: before: press ArrowRight on “Maximum CPU percent”">

14. before: wait 1 s<br>
   <img src="step-14.png" width="320" alt="step 14: before: wait 1 s">

15. before: click “Index status and preferences”<br>
   <img src="step-15.png" width="320" alt="step 15: before: click “Index status and preferences”">

16. before: press ArrowRight on “Maximum CPU percent”<br>
   <img src="step-16.png" width="320" alt="step 16: before: press ArrowRight on “Maximum CPU percent”">

17. before: click “Save”<br>
   <img src="step-17.png" width="320" alt="step 17: before: click “Save”">

18. before: press ArrowLeft on “Maximum CPU percent”<br>
   <img src="step-18.png" width="320" alt="step 18: before: press ArrowLeft on “Maximum CPU percent”">

19. before: wait 1 s<br>
   <img src="step-19.png" width="320" alt="step 19: before: wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="a higher processor limit moves the CPU target: the final screen">
