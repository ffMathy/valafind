# OpenLauncher · Ctrl+Alt+Space closes it again

❌ **Does not hold.** The Given "the launcher was opened with Ctrl+Alt+Space" can't be reached because no Valafind window ever appears. I tapped ctrl+alt+space many times (status "Tapped ctrl+alt+space"), restarted Valafind, clicked the tray icon and ran Valafind from a terminal. Each time the screen stayed black with no window titled "Valafind". The desktop itself works: "Open another app's window" showed the "Another app" window within about 2 s. So the shortcut never opens the launcher, and I could not test closing it with a second Ctrl+Alt+Space.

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
- chose “Restart Valafind” in “Tool to run”
- chose “Run Valafind from a terminal” in “Tool to run”
- chose “Open another app's window” in “Tool to run”

**Steps** (57)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “ctrl+alt+space” into “Keys to hold, such as ctrl+v”">

3. after: click “Tap”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Tap”">

4. 👁 watched, 0.6 s after click “Tap”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 0.6 s after click “Tap”">

5. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 1 s after click “Tap”">

6. 👁 watched, click “Tap”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, click “Tap”">

7. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 0.5 s after click “Tap”">

8. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1 s after click “Tap”">

9. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 1.5 s after click “Tap”">

10. 👁 watched, click “Tap”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, click “Tap”">

11. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after click “Tap”">

12. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after click “Tap”">

13. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after click “Tap”">

14. 👁 watched, choose “Restart Valafind” in “Tool to run”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, choose “Restart Valafind” in “Tool to run”">

15. after: click “Tap”<br>
   <img src="step-15.png" width="512" alt="step 15: after: click “Tap”">

16. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1 s after click “Run tool”">

17. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 2 s after click “Run tool”">

18. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 3 s after click “Run tool”">

19. 👁 watched, click “Tap”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, click “Tap”">

20. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 0.8 s after click “Tap”">

21. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.5 s after click “Tap”">

22. 👁 watched, 2.3 s after click “Tap”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.3 s after click “Tap”">

23. 👁 watched, click “Tap”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, click “Tap”">

24. 👁 watched, 0.8 s after click “Tap”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 0.8 s after click “Tap”">

25. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.5 s after click “Tap”">

26. 👁 watched, 2.3 s after click “Tap”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 2.3 s after click “Tap”">

27. 👁 watched, click “Tray icon”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, click “Tray icon”">

28. 👁 watched, 0.5 s after click “Tray icon”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.5 s after click “Tray icon”">

29. 👁 watched, 1 s after click “Tray icon”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1 s after click “Tray icon”">

30. 👁 watched, 1.5 s after click “Tray icon”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.5 s after click “Tray icon”">

31. 👁 watched, click “Tap”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, click “Tap”">

32. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 0.5 s after click “Tap”">

33. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 1.1 s after click “Tap”">

34. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.5 s after click “Tap”">

35. 👁 watched, click “Tap”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, click “Tap”">

36. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 0.5 s after click “Tap”">

37. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 1 s after click “Tap”">

38. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.5 s after click “Tap”">

39. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 2 s after click “Tap”">

40. after: click “Run tool”<br>
   <img src="step-40.png" width="512" alt="step 40: after: click “Run tool”">

41. 👁 watched, 0.5 s after click “Tap”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 0.5 s after click “Tap”">

42. 👁 watched, 1.1 s after click “Tap”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 1.1 s after click “Tap”">

43. 👁 watched, 1.5 s after click “Tap”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.5 s after click “Tap”">

44. 👁 watched, choose “Run Valafind from a terminal” in “Tool to run”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, choose “Run Valafind from a terminal” in “Tool to run”">

45. after: click “Tap”<br>
   <img src="step-45.png" width="512" alt="step 45: after: click “Tap”">

46. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 1 s after click “Run tool”">

47. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 2 s after click “Run tool”">

48. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 3 s after click “Run tool”">

49. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 4 s after click “Run tool”">

50. after: click “Run tool”<br>
   <img src="step-50.png" width="512" alt="step 50: after: click “Run tool”">

51. 👁 watched, 1 s after click “Tap”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 1 s after click “Tap”">

52. 👁 watched, 2 s after click “Tap”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 2 s after click “Tap”">

53. 👁 watched, choose “Open another app's window” in “Tool to run”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, choose “Open another app's window” in “Tool to run”">

54. after: click “Tap”<br>
   <img src="step-54.png" width="512" alt="step 54: after: click “Tap”">

55. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 1 s after click “Run tool”">

56. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, 2.1 s after click “Run tool”">

57. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 3 s after click “Run tool”">

**The screen it ended on**, after: click “Run tool”

<img src="final.png" width="512" alt="Ctrl+Alt+Space closes it again: the final screen">
