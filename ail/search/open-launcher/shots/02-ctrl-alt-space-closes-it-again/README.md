# OpenLauncher · Ctrl+Alt+Space closes it again

✅ **Holds.** Ctrl+Alt+Space (held down, then let go) opened the launcher; the screen before the last action showed the Valafind window. Tapping Ctrl+Alt+Space once more closed it: all six watched screens and the screen now show only the empty desktop and panel, with no Valafind window. The tools say "Tapped ctrl+alt+space" and "No keys held". Earlier taps had not opened it reliably.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Ctrl+Alt+Space closes it again
Given the launcher was opened with Ctrl+Alt+Space
When the user presses Ctrl+Alt+Space
Then the launcher closes
```

**Test data**

- typed “ctrl+alt+space” into “Keys to hold, such as ctrl+v”

**Steps** (44)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: press Escape on “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: press Escape on “Search files by meaning”">

3. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

4. after: click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Tap”">

5. after: click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Tap”">

6. after: click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Tap”">

7. after: click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Tap”">

8. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 0.6 s after click “Tap”">

9. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.1 s after click “Tap”">

10. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 1.5 s after click “Tap”">

11. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 2.1 s after click “Tap”">

12. after: click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Tap”">

13. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.6 s after click “Tap”">

14. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Tap”">

15. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.5 s after click “Tap”">

16. 👁 watched, click “Tap”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, click “Tap”">

17. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 0.5 s after click “Tap”">

18. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1 s after click “Tap”">

19. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 1.6 s after click “Tap”">

20. 👁 watched, 2.1 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.1 s after click “Tap”">

21. 👁 watched, 2.6 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.6 s after click “Tap”">

22. 👁 watched, 3 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 3 s after click “Tap”">

23. after: click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: after: click “Tap”">

24. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.5 s after click “Tap”">

25. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.1 s after click “Tap”">

26. 👁 watched, 1.6 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.6 s after click “Tap”">

27. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 2 s after click “Tap”">

28. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.5 s after click “Tap”">

29. 👁 watched, click “Hold down”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, click “Hold down”">

30. 👁 watched, 0.6 s after click “Hold down”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 0.6 s after click “Hold down”">

31. 👁 watched, 1.1 s after click “Hold down”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 1.1 s after click “Hold down”">

32. 👁 watched, 1.5 s after click “Hold down”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 1.5 s after click “Hold down”">

33. 👁 watched, 2.1 s after click “Hold down”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 2.1 s after click “Hold down”">

34. after: click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: after: click “Tap”">

35. 👁 watched, 0.5 s after click “Let go”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 0.5 s after click “Let go”">

36. 👁 watched, 1 s after click “Let go”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 1 s after click “Let go”">

37. 👁 watched, 1.6 s after click “Let go”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1.6 s after click “Let go”">

38. after: click “Let go”<br>
   <img src="step-38.png" width="512" alt="step 38: after: click “Let go”">

39. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 0.6 s after click “Tap”">

40. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 1 s after click “Tap”">

41. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 1.5 s after click “Tap”">

42. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 2 s after click “Tap”">

43. 👁 watched, 2.5 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 2.5 s after click “Tap”">

44. 👁 watched, 3.1 s after click “Tap”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 3.1 s after click “Tap”">

**The screen it ended on**, after: click “Tap”

<img src="final.png" width="512" alt="Ctrl+Alt+Space closes it again: the final screen">
