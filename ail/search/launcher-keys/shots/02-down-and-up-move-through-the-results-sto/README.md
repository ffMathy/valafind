# LauncherKeys · Down and Up move through the results, stopping at both ends

✅ **Holds.** After three Down presses from the first row, the third row "travel-budget-tokyo.txt" (0.79) was highlighted and the details pane showed travel-budget-tokyo.txt. After three Up presses, the first row "travel-budget-paris.txt" is highlighted again and the pane shows travel-budget-paris.txt, Match 0.82, with its Paris preview. Outside the Then lines: some intermediate screens seemed to skip the Lisbon row or lag behind the key press (one Up from Tokyo was first seen on Paris). The scenario only states the end rows, and both hold.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: Down and Up move through the results, stopping at both ends
Given three results
When the user presses Down three times
Then the third result is chosen, and the details pane shows it
When the user presses Up three times
Then the first result is chosen again
```

**Test data**

- typed “travel budget” into “Search files by meaning”
- typed “Documents/travel-budget-paris.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for Paris: flights 320 eu…” into “Contents”
- typed “Documents/travel-budget-lisbon.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for Lisbon: flights 210 e…” into “Contents”
- typed “Documents/travel-budget-tokyo.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for Tokyo: flights 780 eu…” into “Contents”
- three text files in ~/Documents: travel-budget-paris.txt, travel-budget-lisbon.txt and travel-budget-tokyo.txt, each a one-line travel budget, so "travel budget" gives three results

**Steps** (77)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “travel budget” into “Search files by meaning”">

3. after: wait 2 s<br>
   <img src="step-03.png" width="512" alt="step 3: after: wait 2 s">

4. after: type “Documents/travel-budget-paris.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “Documents/travel-budget-paris.txt” into “Path in the home folder, such as Docume…”">

5. after: type “Travel budget for Paris: flights 320 eu…” into “Contents”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Travel budget for Paris: flights 320 eu…” into “Contents”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. after: type “Documents/travel-budget-lisbon.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-07.png" width="512" alt="step 7: after: type “Documents/travel-budget-lisbon.txt” into “Path in the home folder, such as Docume…”">

8. after: type “Travel budget for Lisbon: flights 210 e…” into “Contents”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Travel budget for Lisbon: flights 210 e…” into “Contents”">

9. after: click “Run tool”<br>
   <img src="step-09.png" width="512" alt="step 9: after: click “Run tool”">

10. after: type “Documents/travel-budget-tokyo.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-10.png" width="512" alt="step 10: after: type “Documents/travel-budget-tokyo.txt” into “Path in the home folder, such as Docume…”">

11. after: type “Travel budget for Tokyo: flights 780 eu…” into “Contents”<br>
   <img src="step-11.png" width="512" alt="step 11: after: type “Travel budget for Tokyo: flights 780 eu…” into “Contents”">

12. after: click “Run tool”<br>
   <img src="step-12.png" width="512" alt="step 12: after: click “Run tool”">

13. after: wait 5 s<br>
   <img src="step-13.png" width="512" alt="step 13: after: wait 5 s">

14. after: wait 8 s<br>
   <img src="step-14.png" width="512" alt="step 14: after: wait 8 s">

15. after: wait 10 s<br>
   <img src="step-15.png" width="512" alt="step 15: after: wait 10 s">

16. after: wait 10 s<br>
   <img src="step-16.png" width="512" alt="step 16: after: wait 10 s">

17. after: type “travel budget” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: after: type “travel budget” into “Search files by meaning”">

18. after: wait 1.5 s<br>
   <img src="step-18.png" width="512" alt="step 18: after: wait 1.5 s">

19. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: press ArrowDown on “Search files by meaning”">

20. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: press ArrowDown on “Search files by meaning”">

21. after: press ArrowUp on “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: after: press ArrowUp on “Search files by meaning”">

22. after: wait 1 s<br>
   <img src="step-22.png" width="512" alt="step 22: after: wait 1 s">

23. 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”">

24. 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”">

25. 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”">

26. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: after: press ArrowDown on “Search files by meaning”">

27. after: wait 2 s<br>
   <img src="step-27.png" width="512" alt="step 27: after: wait 2 s">

28. 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”">

29. 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”">

30. 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”">

31. 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”">

32. after: press ArrowUp on “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: after: press ArrowUp on “Search files by meaning”">

33. 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”">

34. 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”">

35. 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”">

36. 👁 watched, press ArrowDown on “Search files by meaning”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, press ArrowDown on “Search files by meaning”">

37. 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”">

38. 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”">

39. 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”">

40. 👁 watched, 2.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 2.1 s after press ArrowDown on “Search files by meaning”">

41. after: press ArrowUp on “Search files by meaning”<br>
   <img src="step-41.png" width="512" alt="step 41: after: press ArrowUp on “Search files by meaning”">

42. 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”">

43. 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”">

44. 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”">

45. 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”">

46. after: press ArrowUp on “Search files by meaning”<br>
   <img src="step-46.png" width="512" alt="step 46: after: press ArrowUp on “Search files by meaning”">

47. after: wait 2 s<br>
   <img src="step-47.png" width="512" alt="step 47: after: wait 2 s">

48. 👁 watched, 0.5 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 0.5 s after press ArrowDown on “Search files by meaning”">

49. 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”">

50. 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”">

51. 👁 watched, press ArrowDown on “Search files by meaning”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, press ArrowDown on “Search files by meaning”">

52. 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”">

53. 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”">

54. 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”">

55. 👁 watched, 2.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 2.1 s after press ArrowDown on “Search files by meaning”">

56. 👁 watched, press ArrowDown on “Search files by meaning”<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, press ArrowDown on “Search files by meaning”">

57. 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 0.6 s after press ArrowDown on “Search files by meaning”">

58. 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 1.1 s after press ArrowDown on “Search files by meaning”">

59. 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1.6 s after press ArrowDown on “Search files by meaning”">

60. 👁 watched, 2.1 s after press ArrowDown on “Search files by meaning”<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 2.1 s after press ArrowDown on “Search files by meaning”">

61. 👁 watched, press ArrowUp on “Search files by meaning”<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, press ArrowUp on “Search files by meaning”">

62. 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”">

63. 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”">

64. 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”">

65. 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”">

66. after: press ArrowDown on “Search files by meaning”<br>
   <img src="step-66.png" width="512" alt="step 66: after: press ArrowDown on “Search files by meaning”">

67. 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”">

68. 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”">

69. 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”">

70. 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-70.png" width="512" alt="step 70: 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”">

71. 👁 watched, 2.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-71.png" width="512" alt="step 71: 👁 watched, 2.6 s after press ArrowUp on “Search files by meaning”">

72. 👁 watched, press ArrowUp on “Search files by meaning”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, press ArrowUp on “Search files by meaning”">

73. 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 0.6 s after press ArrowUp on “Search files by meaning”">

74. 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 1.1 s after press ArrowUp on “Search files by meaning”">

75. 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 1.6 s after press ArrowUp on “Search files by meaning”">

76. 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 2.1 s after press ArrowUp on “Search files by meaning”">

77. 👁 watched, 2.6 s after press ArrowUp on “Search files by meaning”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 2.6 s after press ArrowUp on “Search files by meaning”">

**The screen it ended on**, after: press ArrowUp on “Search files by meaning”

<img src="final.png" width="512" alt="Down and Up move through the results, stopping at both ends: the final screen">
