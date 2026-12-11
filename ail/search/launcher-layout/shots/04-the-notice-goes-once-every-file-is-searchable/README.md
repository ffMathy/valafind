# LauncherLayout · the notice goes once every file is searchable

✅ **Holds.** Earlier, with the query "garden vegetables" showing, the yellow notice said 50% of files were searchable. Once indexing finished, the notice is gone: "Best matches by meaning" sits right under the header. The footer's left end reads "✓ Up to date" (green tick plus "Up to date"). The footer is partly covered by the desktop tools strip, but the text can be read.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the notice goes once every file is searchable
Given the notice is shown
When indexing finishes
Then the notice is gone, and the footer reads "✓ Up to date"
```

**Test data**

- typed “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden plan: tomatoes along the south f…” into “Contents”
- typed “garden vegetables” into “Search files by meaning”
- typed “Documents/vegetable-notes.txt” into “Path in the home folder, such as Docume…”
- ~/Documents/garden-plan.txt saved with a garden plan text, then indexed
- indexing paused, ~/Documents/vegetable-notes.txt saved, indexing resumed so it had a file left to index

**Steps** (60)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”">

3. before: type “Garden plan: tomatoes along the south f…” into “Contents”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “Garden plan: tomatoes along the south f…” into “Contents”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 0.6 s after click “Run tool”">

6. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1 s after click “Run tool”">

7. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.6 s after click “Run tool”">

8. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 2.1 s after click “Run tool”">

9. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2.6 s after click “Run tool”">

10. 👁 watched, type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, type “garden vegetables” into “Search files by meaning”">

11. 👁 watched, 0.5 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 0.5 s after type “garden vegetables” into “Search files by meaning”">

12. 👁 watched, 1.1 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 1.1 s after type “garden vegetables” into “Search files by meaning”">

13. 👁 watched, 1.6 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.6 s after type “garden vegetables” into “Search files by meaning”">

14. 👁 watched, 2.1 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 2.1 s after type “garden vegetables” into “Search files by meaning”">

15. 👁 watched, 2.6 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2.6 s after type “garden vegetables” into “Search files by meaning”">

16. 👁 watched, 3 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 3 s after type “garden vegetables” into “Search files by meaning”">

17. 👁 watched, 3.5 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 3.5 s after type “garden vegetables” into “Search files by meaning”">

18. 👁 watched, 4 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 4 s after type “garden vegetables” into “Search files by meaning”">

19. 👁 watched, 4.5 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 4.5 s after type “garden vegetables” into “Search files by meaning”">

20. 👁 watched, 5.1 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 5.1 s after type “garden vegetables” into “Search files by meaning”">

21. 👁 watched, 5.5 s after type “garden vegetables” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 5.5 s after type “garden vegetables” into “Search files by meaning”">

22. 👁 watched, click “Main menu”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, click “Main menu”">

23. before: click “Main menu”<br>
   <img src="step-23.png" width="320" alt="step 23: before: click “Main menu”">

24. before: click “Pause indexing”<br>
   <img src="step-24.png" width="320" alt="step 24: before: click “Pause indexing”">

25. before: wait 0.8 s<br>
   <img src="step-25.png" width="320" alt="step 25: before: wait 0.8 s">

26. before: click “Pause indexing”<br>
   <img src="step-26.png" width="320" alt="step 26: before: click “Pause indexing”">

27. before: type “Documents/vegetable-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-27.png" width="320" alt="step 27: before: type “Documents/vegetable-notes.txt” into “Path in the home folder, such as Docume…”">

28. before: click “Run tool”<br>
   <img src="step-28.png" width="320" alt="step 28: before: click “Run tool”">

29. before: click “Resume”<br>
   <img src="step-29.png" width="320" alt="step 29: before: click “Resume”">

30. 👁 watched, 0.8 s after click “Resume”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 0.8 s after click “Resume”">

31. 👁 watched, 1.5 s after click “Resume”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 1.5 s after click “Resume”">

32. 👁 watched, 2.1 s after click “Resume”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 2.1 s after click “Resume”">

33. 👁 watched, 2.9 s after click “Resume”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 2.9 s after click “Resume”">

34. 👁 watched, 3.5 s after click “Resume”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 3.5 s after click “Resume”">

35. 👁 watched, 4.3 s after click “Resume”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 4.3 s after click “Resume”">

36. 👁 watched, 5 s after click “Resume”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, 5 s after click “Resume”">

37. 👁 watched, 5.6 s after click “Resume”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, 5.6 s after click “Resume”">

38. 👁 watched, 6.4 s after click “Resume”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 6.4 s after click “Resume”">

39. 👁 watched, 7 s after click “Resume”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, 7 s after click “Resume”">

40. 👁 watched, 7.7 s after click “Resume”<br>
   <img src="step-40.png" width="320" alt="step 40: 👁 watched, 7.7 s after click “Resume”">

41. 👁 watched, 8.5 s after click “Resume”<br>
   <img src="step-41.png" width="320" alt="step 41: 👁 watched, 8.5 s after click “Resume”">

42. 👁 watched, 9.2 s after click “Resume”<br>
   <img src="step-42.png" width="320" alt="step 42: 👁 watched, 9.2 s after click “Resume”">

43. 👁 watched, wait 1 s<br>
   <img src="step-43.png" width="320" alt="step 43: 👁 watched, wait 1 s">

44. 👁 watched, 1.5 s after wait 1 s<br>
   <img src="step-44.png" width="320" alt="step 44: 👁 watched, 1.5 s after wait 1 s">

45. 👁 watched, 3.1 s after wait 1 s<br>
   <img src="step-45.png" width="320" alt="step 45: 👁 watched, 3.1 s after wait 1 s">

46. 👁 watched, 4.6 s after wait 1 s<br>
   <img src="step-46.png" width="320" alt="step 46: 👁 watched, 4.6 s after wait 1 s">

47. 👁 watched, 6.1 s after wait 1 s<br>
   <img src="step-47.png" width="320" alt="step 47: 👁 watched, 6.1 s after wait 1 s">

48. 👁 watched, 7.6 s after wait 1 s<br>
   <img src="step-48.png" width="320" alt="step 48: 👁 watched, 7.6 s after wait 1 s">

49. 👁 watched, wait 1 s<br>
   <img src="step-49.png" width="320" alt="step 49: 👁 watched, wait 1 s">

50. 👁 watched, 2.6 s after wait 1 s<br>
   <img src="step-50.png" width="320" alt="step 50: 👁 watched, 2.6 s after wait 1 s">

51. 👁 watched, 5.1 s after wait 1 s<br>
   <img src="step-51.png" width="320" alt="step 51: 👁 watched, 5.1 s after wait 1 s">

52. 👁 watched, 7.6 s after wait 1 s<br>
   <img src="step-52.png" width="320" alt="step 52: 👁 watched, 7.6 s after wait 1 s">

53. 👁 watched, wait 1 s<br>
   <img src="step-53.png" width="320" alt="step 53: 👁 watched, wait 1 s">

54. 👁 watched, 2.6 s after wait 1 s<br>
   <img src="step-54.png" width="320" alt="step 54: 👁 watched, 2.6 s after wait 1 s">

55. 👁 watched, 5 s after wait 1 s<br>
   <img src="step-55.png" width="320" alt="step 55: 👁 watched, 5 s after wait 1 s">

56. 👁 watched, 7.6 s after wait 1 s<br>
   <img src="step-56.png" width="320" alt="step 56: 👁 watched, 7.6 s after wait 1 s">

57. 👁 watched, wait 1 s<br>
   <img src="step-57.png" width="320" alt="step 57: 👁 watched, wait 1 s">

58. 👁 watched, 3 s after wait 1 s<br>
   <img src="step-58.png" width="320" alt="step 58: 👁 watched, 3 s after wait 1 s">

59. 👁 watched, 6.1 s after wait 1 s<br>
   <img src="step-59.png" width="320" alt="step 59: 👁 watched, 6.1 s after wait 1 s">

60. 👁 watched, 9.1 s after wait 1 s<br>
   <img src="step-60.png" width="320" alt="step 60: 👁 watched, 9.1 s after wait 1 s">

**The screen it ended on**

<img src="final.png" width="480" alt="the notice goes once every file is searchable: the final screen">
