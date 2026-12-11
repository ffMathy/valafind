# LauncherMessages · a search on the way from the hint

✅ **Holds.** I typed "south fence" into the empty box while the hint was shown. The hint's title changed from "Search your files by meaning" to "Searching…" while the first search ran. It stayed until the results came: "2 results · 520 ms" with garden-plan.txt and lease-notes.txt, which replaced the hint.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a search on the way from the hint
Given a few files are indexed, so a search reads the question with the model and takes a moment
And the hint is shown
When the user types and the first search has not answered yet
Then the hint's title reads "Searching…" until the results come
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the flat lease: we negotiated …” into “Contents”
- typed “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”
- typed “Garden plan for spring: plant tomatoes …” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- typed “plans for the garden in spring” into “Search files by meaning”
- typed “where did I put the tractor notes” into “Search files by meaning”
- typed “tomato planting ideas” into “Search files by meaning”
- typed “BackSpace” into “Keys to hold, such as ctrl+v”
- typed “deposit for the flat” into “Search files by meaning”
- typed “tractor parts for the workshop” into “Search files by meaning”
- typed “herb bed by the kitchen” into “Search files by meaning”
- typed “kitchen door” into “Search files by meaning”
- typed “south fence” into “Search files by meaning”
- ~/Documents/lease-notes.txt: "Notes on the flat lease: we negotiated the deposit down to two months' rent with the landlord."
- ~/Documents/garden-plan.txt: "Garden plan for spring: plant tomatoes along the south fence and move the herb bed near the kitchen door."

**Steps** (227)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

3. after: type “Notes on the flat lease: we negotiated …” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes on the flat lease: we negotiated …” into “Contents”">

4. after: click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: after: click “Run tool”">

5. after: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/garden-plan.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Garden plan for spring: plant tomatoes …” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Garden plan for spring: plant tomatoes …” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 2 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 2 s">

9. after: wait 3 s<br>
   <img src="step-09.png" width="512" alt="step 9: after: wait 3 s">

10. 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 0.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

11. 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

12. 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 0.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

13. 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 0.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

14. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

15. 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 1.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

16. 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

17. 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

18. 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 1.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

19. 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 2.3 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 2.5 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

22. 👁 watched, 2.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.7 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

23. 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 2.9 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

24. 👁 watched, wait 1 s<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, wait 1 s">

25. 👁 watched, 0.6 s after wait 1 s<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 0.6 s after wait 1 s">

26. 👁 watched, 1.1 s after wait 1 s<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 1.1 s after wait 1 s">

27. 👁 watched, 1.5 s after wait 1 s<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 1.5 s after wait 1 s">

28. 👁 watched, 2.1 s after wait 1 s<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 2.1 s after wait 1 s">

29. 👁 watched, 2.6 s after wait 1 s<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 2.6 s after wait 1 s">

30. 👁 watched, 3 s after wait 1 s<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 3 s after wait 1 s">

31. 👁 watched, 3.5 s after wait 1 s<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 3.5 s after wait 1 s">

32. 👁 watched, 4.1 s after wait 1 s<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 4.1 s after wait 1 s">

33. 👁 watched, 4.5 s after wait 1 s<br>
   <img src="step-33.png" width="512" alt="step 33: 👁 watched, 4.5 s after wait 1 s">

34. 👁 watched, 5 s after wait 1 s<br>
   <img src="step-34.png" width="512" alt="step 34: 👁 watched, 5 s after wait 1 s">

35. 👁 watched, 5.5 s after wait 1 s<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 5.5 s after wait 1 s">

36. 👁 watched, 6.1 s after wait 1 s<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 6.1 s after wait 1 s">

37. 👁 watched, 6.6 s after wait 1 s<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 6.6 s after wait 1 s">

38. 👁 watched, 7.1 s after wait 1 s<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 7.1 s after wait 1 s">

39. 👁 watched, 7.6 s after wait 1 s<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 7.6 s after wait 1 s">

40. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, type “” into “Search files by meaning”">

41. after: type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-41.png" width="512" alt="step 41: after: type “the lease where we negotiated the depos…” into “Search files by meaning”">

42. after: press Control+a on “Search files by meaning”<br>
   <img src="step-42.png" width="512" alt="step 42: after: press Control+a on “Search files by meaning”">

43. after: press Backspace on “Search files by meaning”<br>
   <img src="step-43.png" width="512" alt="step 43: after: press Backspace on “Search files by meaning”">

44. after: click “Search files by meaning”<br>
   <img src="step-44.png" width="512" alt="step 44: after: click “Search files by meaning”">

45. 👁 watched, 0.2 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-45.png" width="512" alt="step 45: 👁 watched, 0.2 s after type “plans for the garden in spring” into “Search files by meaning”">

46. 👁 watched, 0.5 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-46.png" width="512" alt="step 46: 👁 watched, 0.5 s after type “plans for the garden in spring” into “Search files by meaning”">

47. 👁 watched, 0.6 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.6 s after type “plans for the garden in spring” into “Search files by meaning”">

48. 👁 watched, 0.9 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 0.9 s after type “plans for the garden in spring” into “Search files by meaning”">

49. 👁 watched, 1.1 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.1 s after type “plans for the garden in spring” into “Search files by meaning”">

50. 👁 watched, 1.3 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 1.3 s after type “plans for the garden in spring” into “Search files by meaning”">

51. 👁 watched, 1.5 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 1.5 s after type “plans for the garden in spring” into “Search files by meaning”">

52. 👁 watched, 1.6 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 1.6 s after type “plans for the garden in spring” into “Search files by meaning”">

53. 👁 watched, 1.9 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-53.png" width="512" alt="step 53: 👁 watched, 1.9 s after type “plans for the garden in spring” into “Search files by meaning”">

54. 👁 watched, 2.1 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-54.png" width="512" alt="step 54: 👁 watched, 2.1 s after type “plans for the garden in spring” into “Search files by meaning”">

55. 👁 watched, 2.3 s after type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-55.png" width="512" alt="step 55: 👁 watched, 2.3 s after type “plans for the garden in spring” into “Search files by meaning”">

56. 👁 watched, wait 3 s<br>
   <img src="step-56.png" width="512" alt="step 56: 👁 watched, wait 3 s">

57. 👁 watched, 0.4 s after wait 3 s<br>
   <img src="step-57.png" width="512" alt="step 57: 👁 watched, 0.4 s after wait 3 s">

58. 👁 watched, 0.7 s after wait 3 s<br>
   <img src="step-58.png" width="512" alt="step 58: 👁 watched, 0.7 s after wait 3 s">

59. 👁 watched, 1 s after wait 3 s<br>
   <img src="step-59.png" width="512" alt="step 59: 👁 watched, 1 s after wait 3 s">

60. 👁 watched, 1.3 s after wait 3 s<br>
   <img src="step-60.png" width="512" alt="step 60: 👁 watched, 1.3 s after wait 3 s">

61. 👁 watched, 1.6 s after wait 3 s<br>
   <img src="step-61.png" width="512" alt="step 61: 👁 watched, 1.6 s after wait 3 s">

62. 👁 watched, 1.9 s after wait 3 s<br>
   <img src="step-62.png" width="512" alt="step 62: 👁 watched, 1.9 s after wait 3 s">

63. 👁 watched, 2.2 s after wait 3 s<br>
   <img src="step-63.png" width="512" alt="step 63: 👁 watched, 2.2 s after wait 3 s">

64. 👁 watched, 2.5 s after wait 3 s<br>
   <img src="step-64.png" width="512" alt="step 64: 👁 watched, 2.5 s after wait 3 s">

65. 👁 watched, 2.8 s after wait 3 s<br>
   <img src="step-65.png" width="512" alt="step 65: 👁 watched, 2.8 s after wait 3 s">

66. 👁 watched, 3.1 s after wait 3 s<br>
   <img src="step-66.png" width="512" alt="step 66: 👁 watched, 3.1 s after wait 3 s">

67. 👁 watched, 3.3 s after wait 3 s<br>
   <img src="step-67.png" width="512" alt="step 67: 👁 watched, 3.3 s after wait 3 s">

68. 👁 watched, 3.6 s after wait 3 s<br>
   <img src="step-68.png" width="512" alt="step 68: 👁 watched, 3.6 s after wait 3 s">

69. 👁 watched, press Backspace on “Search files by meaning”<br>
   <img src="step-69.png" width="512" alt="step 69: 👁 watched, press Backspace on “Search files by meaning”">

70. after: type “plans for the garden in spring” into “Search files by meaning”<br>
   <img src="step-70.png" width="512" alt="step 70: after: type “plans for the garden in spring” into “Search files by meaning”">

71. after: type “” into “Search files by meaning”<br>
   <img src="step-71.png" width="512" alt="step 71: after: type “” into “Search files by meaning”">

72. 👁 watched, 0.2 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-72.png" width="512" alt="step 72: 👁 watched, 0.2 s after type “where did I put the tractor notes” into “Search files by meaning”">

73. 👁 watched, 0.5 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-73.png" width="512" alt="step 73: 👁 watched, 0.5 s after type “where did I put the tractor notes” into “Search files by meaning”">

74. 👁 watched, 0.7 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-74.png" width="512" alt="step 74: 👁 watched, 0.7 s after type “where did I put the tractor notes” into “Search files by meaning”">

75. 👁 watched, 0.9 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-75.png" width="512" alt="step 75: 👁 watched, 0.9 s after type “where did I put the tractor notes” into “Search files by meaning”">

76. 👁 watched, 1.1 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-76.png" width="512" alt="step 76: 👁 watched, 1.1 s after type “where did I put the tractor notes” into “Search files by meaning”">

77. 👁 watched, 1.3 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-77.png" width="512" alt="step 77: 👁 watched, 1.3 s after type “where did I put the tractor notes” into “Search files by meaning”">

78. 👁 watched, 1.5 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-78.png" width="512" alt="step 78: 👁 watched, 1.5 s after type “where did I put the tractor notes” into “Search files by meaning”">

79. 👁 watched, 1.7 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-79.png" width="512" alt="step 79: 👁 watched, 1.7 s after type “where did I put the tractor notes” into “Search files by meaning”">

80. 👁 watched, 1.9 s after type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-80.png" width="512" alt="step 80: 👁 watched, 1.9 s after type “where did I put the tractor notes” into “Search files by meaning”">

81. 👁 watched, wait 1 s<br>
   <img src="step-81.png" width="512" alt="step 81: 👁 watched, wait 1 s">

82. 👁 watched, 0.3 s after wait 1 s<br>
   <img src="step-82.png" width="512" alt="step 82: 👁 watched, 0.3 s after wait 1 s">

83. 👁 watched, 0.6 s after wait 1 s<br>
   <img src="step-83.png" width="512" alt="step 83: 👁 watched, 0.6 s after wait 1 s">

84. 👁 watched, 0.8 s after wait 1 s<br>
   <img src="step-84.png" width="512" alt="step 84: 👁 watched, 0.8 s after wait 1 s">

85. 👁 watched, 1.1 s after wait 1 s<br>
   <img src="step-85.png" width="512" alt="step 85: 👁 watched, 1.1 s after wait 1 s">

86. 👁 watched, 1.3 s after wait 1 s<br>
   <img src="step-86.png" width="512" alt="step 86: 👁 watched, 1.3 s after wait 1 s">

87. 👁 watched, 1.5 s after wait 1 s<br>
   <img src="step-87.png" width="512" alt="step 87: 👁 watched, 1.5 s after wait 1 s">

88. 👁 watched, 1.8 s after wait 1 s<br>
   <img src="step-88.png" width="512" alt="step 88: 👁 watched, 1.8 s after wait 1 s">

89. 👁 watched, 2.1 s after wait 1 s<br>
   <img src="step-89.png" width="512" alt="step 89: 👁 watched, 2.1 s after wait 1 s">

90. 👁 watched, 2.4 s after wait 1 s<br>
   <img src="step-90.png" width="512" alt="step 90: 👁 watched, 2.4 s after wait 1 s">

91. 👁 watched, 2.6 s after wait 1 s<br>
   <img src="step-91.png" width="512" alt="step 91: 👁 watched, 2.6 s after wait 1 s">

92. 👁 watched, 2.9 s after wait 1 s<br>
   <img src="step-92.png" width="512" alt="step 92: 👁 watched, 2.9 s after wait 1 s">

93. 👁 watched, 3.1 s after wait 1 s<br>
   <img src="step-93.png" width="512" alt="step 93: 👁 watched, 3.1 s after wait 1 s">

94. 👁 watched, 3.3 s after wait 1 s<br>
   <img src="step-94.png" width="512" alt="step 94: 👁 watched, 3.3 s after wait 1 s">

95. 👁 watched, 3.6 s after wait 1 s<br>
   <img src="step-95.png" width="512" alt="step 95: 👁 watched, 3.6 s after wait 1 s">

96. 👁 watched, 3.8 s after wait 1 s<br>
   <img src="step-96.png" width="512" alt="step 96: 👁 watched, 3.8 s after wait 1 s">

97. 👁 watched, press Backspace on “Search files by meaning”<br>
   <img src="step-97.png" width="512" alt="step 97: 👁 watched, press Backspace on “Search files by meaning”">

98. after: type “where did I put the tractor notes” into “Search files by meaning”<br>
   <img src="step-98.png" width="512" alt="step 98: after: type “where did I put the tractor notes” into “Search files by meaning”">

99. after: type “” into “Search files by meaning”<br>
   <img src="step-99.png" width="512" alt="step 99: after: type “” into “Search files by meaning”">

100. 👁 watched, 0.3 s after type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-100.png" width="512" alt="step 100: 👁 watched, 0.3 s after type “tomato planting ideas” into “Search files by meaning”">

101. 👁 watched, 0.5 s after type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-101.png" width="512" alt="step 101: 👁 watched, 0.5 s after type “tomato planting ideas” into “Search files by meaning”">

102. 👁 watched, 0.7 s after type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-102.png" width="512" alt="step 102: 👁 watched, 0.7 s after type “tomato planting ideas” into “Search files by meaning”">

103. 👁 watched, 0.9 s after type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-103.png" width="512" alt="step 103: 👁 watched, 0.9 s after type “tomato planting ideas” into “Search files by meaning”">

104. 👁 watched, 1.1 s after type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-104.png" width="512" alt="step 104: 👁 watched, 1.1 s after type “tomato planting ideas” into “Search files by meaning”">

105. 👁 watched, 1.3 s after type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-105.png" width="512" alt="step 105: 👁 watched, 1.3 s after type “tomato planting ideas” into “Search files by meaning”">

106. 👁 watched, wait 2 s<br>
   <img src="step-106.png" width="512" alt="step 106: 👁 watched, wait 2 s">

107. 👁 watched, 0.3 s after wait 2 s<br>
   <img src="step-107.png" width="512" alt="step 107: 👁 watched, 0.3 s after wait 2 s">

108. 👁 watched, 0.6 s after wait 2 s<br>
   <img src="step-108.png" width="512" alt="step 108: 👁 watched, 0.6 s after wait 2 s">

109. 👁 watched, 0.8 s after wait 2 s<br>
   <img src="step-109.png" width="512" alt="step 109: 👁 watched, 0.8 s after wait 2 s">

110. 👁 watched, 1.1 s after wait 2 s<br>
   <img src="step-110.png" width="512" alt="step 110: 👁 watched, 1.1 s after wait 2 s">

111. 👁 watched, 1.3 s after wait 2 s<br>
   <img src="step-111.png" width="512" alt="step 111: 👁 watched, 1.3 s after wait 2 s">

112. 👁 watched, 1.5 s after wait 2 s<br>
   <img src="step-112.png" width="512" alt="step 112: 👁 watched, 1.5 s after wait 2 s">

113. 👁 watched, 1.8 s after wait 2 s<br>
   <img src="step-113.png" width="512" alt="step 113: 👁 watched, 1.8 s after wait 2 s">

114. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-114.png" width="512" alt="step 114: 👁 watched, press Control+a on “Search files by meaning”">

115. after: type “tomato planting ideas” into “Search files by meaning”<br>
   <img src="step-115.png" width="512" alt="step 115: after: type “tomato planting ideas” into “Search files by meaning”">

116. after: press Backspace on “Search files by meaning”<br>
   <img src="step-116.png" width="512" alt="step 116: after: press Backspace on “Search files by meaning”">

117. after: type “BackSpace” into “Keys to hold, such as ctrl+v”<br>
   <img src="step-117.png" width="512" alt="step 117: after: type “BackSpace” into “Keys to hold, such as ctrl+v”">

118. 👁 watched, 0.2 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-118.png" width="512" alt="step 118: 👁 watched, 0.2 s after type “deposit for the flat” into “Search files by meaning”">

119. 👁 watched, 0.4 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-119.png" width="512" alt="step 119: 👁 watched, 0.4 s after type “deposit for the flat” into “Search files by meaning”">

120. 👁 watched, 0.6 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-120.png" width="512" alt="step 120: 👁 watched, 0.6 s after type “deposit for the flat” into “Search files by meaning”">

121. 👁 watched, 0.8 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-121.png" width="512" alt="step 121: 👁 watched, 0.8 s after type “deposit for the flat” into “Search files by meaning”">

122. 👁 watched, 1.1 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-122.png" width="512" alt="step 122: 👁 watched, 1.1 s after type “deposit for the flat” into “Search files by meaning”">

123. 👁 watched, 1.3 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-123.png" width="512" alt="step 123: 👁 watched, 1.3 s after type “deposit for the flat” into “Search files by meaning”">

124. 👁 watched, 1.5 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-124.png" width="512" alt="step 124: 👁 watched, 1.5 s after type “deposit for the flat” into “Search files by meaning”">

125. 👁 watched, 1.6 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-125.png" width="512" alt="step 125: 👁 watched, 1.6 s after type “deposit for the flat” into “Search files by meaning”">

126. 👁 watched, 1.8 s after type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-126.png" width="512" alt="step 126: 👁 watched, 1.8 s after type “deposit for the flat” into “Search files by meaning”">

127. 👁 watched, wait 1 s<br>
   <img src="step-127.png" width="512" alt="step 127: 👁 watched, wait 1 s">

128. 👁 watched, 0.3 s after wait 1 s<br>
   <img src="step-128.png" width="512" alt="step 128: 👁 watched, 0.3 s after wait 1 s">

129. 👁 watched, 0.6 s after wait 1 s<br>
   <img src="step-129.png" width="512" alt="step 129: 👁 watched, 0.6 s after wait 1 s">

130. 👁 watched, 0.8 s after wait 1 s<br>
   <img src="step-130.png" width="512" alt="step 130: 👁 watched, 0.8 s after wait 1 s">

131. 👁 watched, 1.1 s after wait 1 s<br>
   <img src="step-131.png" width="512" alt="step 131: 👁 watched, 1.1 s after wait 1 s">

132. 👁 watched, 1.3 s after wait 1 s<br>
   <img src="step-132.png" width="512" alt="step 132: 👁 watched, 1.3 s after wait 1 s">

133. 👁 watched, 1.6 s after wait 1 s<br>
   <img src="step-133.png" width="512" alt="step 133: 👁 watched, 1.6 s after wait 1 s">

134. 👁 watched, 1.8 s after wait 1 s<br>
   <img src="step-134.png" width="512" alt="step 134: 👁 watched, 1.8 s after wait 1 s">

135. 👁 watched, 2.1 s after wait 1 s<br>
   <img src="step-135.png" width="512" alt="step 135: 👁 watched, 2.1 s after wait 1 s">

136. 👁 watched, 2.3 s after wait 1 s<br>
   <img src="step-136.png" width="512" alt="step 136: 👁 watched, 2.3 s after wait 1 s">

137. 👁 watched, 2.6 s after wait 1 s<br>
   <img src="step-137.png" width="512" alt="step 137: 👁 watched, 2.6 s after wait 1 s">

138. 👁 watched, 2.8 s after wait 1 s<br>
   <img src="step-138.png" width="512" alt="step 138: 👁 watched, 2.8 s after wait 1 s">

139. 👁 watched, 3.1 s after wait 1 s<br>
   <img src="step-139.png" width="512" alt="step 139: 👁 watched, 3.1 s after wait 1 s">

140. 👁 watched, 3.3 s after wait 1 s<br>
   <img src="step-140.png" width="512" alt="step 140: 👁 watched, 3.3 s after wait 1 s">

141. 👁 watched, 3.6 s after wait 1 s<br>
   <img src="step-141.png" width="512" alt="step 141: 👁 watched, 3.6 s after wait 1 s">

142. 👁 watched, 3.8 s after wait 1 s<br>
   <img src="step-142.png" width="512" alt="step 142: 👁 watched, 3.8 s after wait 1 s">

143. 👁 watched, press Backspace on “Search files by meaning”<br>
   <img src="step-143.png" width="512" alt="step 143: 👁 watched, press Backspace on “Search files by meaning”">

144. after: type “deposit for the flat” into “Search files by meaning”<br>
   <img src="step-144.png" width="512" alt="step 144: after: type “deposit for the flat” into “Search files by meaning”">

145. after: click “Tap”<br>
   <img src="step-145.png" width="512" alt="step 145: after: click “Tap”">

146. 👁 watched, 0.3 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-146.png" width="512" alt="step 146: 👁 watched, 0.3 s after type “tractor parts for the workshop” into “Search files by meaning”">

147. 👁 watched, 0.5 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-147.png" width="512" alt="step 147: 👁 watched, 0.5 s after type “tractor parts for the workshop” into “Search files by meaning”">

148. 👁 watched, 0.7 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-148.png" width="512" alt="step 148: 👁 watched, 0.7 s after type “tractor parts for the workshop” into “Search files by meaning”">

149. 👁 watched, 0.9 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-149.png" width="512" alt="step 149: 👁 watched, 0.9 s after type “tractor parts for the workshop” into “Search files by meaning”">

150. 👁 watched, 1.1 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-150.png" width="512" alt="step 150: 👁 watched, 1.1 s after type “tractor parts for the workshop” into “Search files by meaning”">

151. 👁 watched, 1.3 s after type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-151.png" width="512" alt="step 151: 👁 watched, 1.3 s after type “tractor parts for the workshop” into “Search files by meaning”">

152. 👁 watched, wait 1 s<br>
   <img src="step-152.png" width="512" alt="step 152: 👁 watched, wait 1 s">

153. 👁 watched, 0.3 s after wait 1 s<br>
   <img src="step-153.png" width="512" alt="step 153: 👁 watched, 0.3 s after wait 1 s">

154. 👁 watched, 0.4 s after wait 1 s<br>
   <img src="step-154.png" width="512" alt="step 154: 👁 watched, 0.4 s after wait 1 s">

155. 👁 watched, 0.6 s after wait 1 s<br>
   <img src="step-155.png" width="512" alt="step 155: 👁 watched, 0.6 s after wait 1 s">

156. 👁 watched, 0.9 s after wait 1 s<br>
   <img src="step-156.png" width="512" alt="step 156: 👁 watched, 0.9 s after wait 1 s">

157. 👁 watched, 1 s after wait 1 s<br>
   <img src="step-157.png" width="512" alt="step 157: 👁 watched, 1 s after wait 1 s">

158. 👁 watched, 1.2 s after wait 1 s<br>
   <img src="step-158.png" width="512" alt="step 158: 👁 watched, 1.2 s after wait 1 s">

159. 👁 watched, 1.4 s after wait 1 s<br>
   <img src="step-159.png" width="512" alt="step 159: 👁 watched, 1.4 s after wait 1 s">

160. 👁 watched, 1.7 s after wait 1 s<br>
   <img src="step-160.png" width="512" alt="step 160: 👁 watched, 1.7 s after wait 1 s">

161. 👁 watched, 1.9 s after wait 1 s<br>
   <img src="step-161.png" width="512" alt="step 161: 👁 watched, 1.9 s after wait 1 s">

162. 👁 watched, 2.1 s after wait 1 s<br>
   <img src="step-162.png" width="512" alt="step 162: 👁 watched, 2.1 s after wait 1 s">

163. 👁 watched, 2.3 s after wait 1 s<br>
   <img src="step-163.png" width="512" alt="step 163: 👁 watched, 2.3 s after wait 1 s">

164. 👁 watched, 2.5 s after wait 1 s<br>
   <img src="step-164.png" width="512" alt="step 164: 👁 watched, 2.5 s after wait 1 s">

165. 👁 watched, 2.7 s after wait 1 s<br>
   <img src="step-165.png" width="512" alt="step 165: 👁 watched, 2.7 s after wait 1 s">

166. 👁 watched, 2.9 s after wait 1 s<br>
   <img src="step-166.png" width="512" alt="step 166: 👁 watched, 2.9 s after wait 1 s">

167. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-167.png" width="512" alt="step 167: 👁 watched, press Control+a on “Search files by meaning”">

168. after: type “tractor parts for the workshop” into “Search files by meaning”<br>
   <img src="step-168.png" width="512" alt="step 168: after: type “tractor parts for the workshop” into “Search files by meaning”">

169. after: press Backspace on “Search files by meaning”<br>
   <img src="step-169.png" width="512" alt="step 169: after: press Backspace on “Search files by meaning”">

170. after: click “Tap”<br>
   <img src="step-170.png" width="512" alt="step 170: after: click “Tap”">

171. 👁 watched, 0.3 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-171.png" width="512" alt="step 171: 👁 watched, 0.3 s after type “herb bed by the kitchen” into “Search files by meaning”">

172. 👁 watched, 0.5 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-172.png" width="512" alt="step 172: 👁 watched, 0.5 s after type “herb bed by the kitchen” into “Search files by meaning”">

173. 👁 watched, 0.7 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-173.png" width="512" alt="step 173: 👁 watched, 0.7 s after type “herb bed by the kitchen” into “Search files by meaning”">

174. 👁 watched, 0.9 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-174.png" width="512" alt="step 174: 👁 watched, 0.9 s after type “herb bed by the kitchen” into “Search files by meaning”">

175. 👁 watched, 1.1 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-175.png" width="512" alt="step 175: 👁 watched, 1.1 s after type “herb bed by the kitchen” into “Search files by meaning”">

176. 👁 watched, 1.3 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-176.png" width="512" alt="step 176: 👁 watched, 1.3 s after type “herb bed by the kitchen” into “Search files by meaning”">

177. 👁 watched, 1.5 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-177.png" width="512" alt="step 177: 👁 watched, 1.5 s after type “herb bed by the kitchen” into “Search files by meaning”">

178. 👁 watched, 1.7 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-178.png" width="512" alt="step 178: 👁 watched, 1.7 s after type “herb bed by the kitchen” into “Search files by meaning”">

179. 👁 watched, 1.9 s after type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-179.png" width="512" alt="step 179: 👁 watched, 1.9 s after type “herb bed by the kitchen” into “Search files by meaning”">

180. 👁 watched, click “Search files by meaning”<br>
   <img src="step-180.png" width="512" alt="step 180: 👁 watched, click “Search files by meaning”">

181. after: type “herb bed by the kitchen” into “Search files by meaning”<br>
   <img src="step-181.png" width="512" alt="step 181: after: type “herb bed by the kitchen” into “Search files by meaning”">

182. after: press Control+a on “Search files by meaning”<br>
   <img src="step-182.png" width="512" alt="step 182: after: press Control+a on “Search files by meaning”">

183. after: press Backspace on “Search files by meaning”<br>
   <img src="step-183.png" width="512" alt="step 183: after: press Backspace on “Search files by meaning”">

184. after: click “Tap”<br>
   <img src="step-184.png" width="512" alt="step 184: after: click “Tap”">

185. 👁 watched, 0.3 s after type “kitchen door” into “Search files by meaning”<br>
   <img src="step-185.png" width="512" alt="step 185: 👁 watched, 0.3 s after type “kitchen door” into “Search files by meaning”">

186. 👁 watched, 0.5 s after type “kitchen door” into “Search files by meaning”<br>
   <img src="step-186.png" width="512" alt="step 186: 👁 watched, 0.5 s after type “kitchen door” into “Search files by meaning”">

187. 👁 watched, 0.7 s after type “kitchen door” into “Search files by meaning”<br>
   <img src="step-187.png" width="512" alt="step 187: 👁 watched, 0.7 s after type “kitchen door” into “Search files by meaning”">

188. 👁 watched, 0.8 s after type “kitchen door” into “Search files by meaning”<br>
   <img src="step-188.png" width="512" alt="step 188: 👁 watched, 0.8 s after type “kitchen door” into “Search files by meaning”">

189. 👁 watched, 1 s after type “kitchen door” into “Search files by meaning”<br>
   <img src="step-189.png" width="512" alt="step 189: 👁 watched, 1 s after type “kitchen door” into “Search files by meaning”">

190. 👁 watched, 1.2 s after type “kitchen door” into “Search files by meaning”<br>
   <img src="step-190.png" width="512" alt="step 190: 👁 watched, 1.2 s after type “kitchen door” into “Search files by meaning”">

191. 👁 watched, press k on “Search files by meaning”<br>
   <img src="step-191.png" width="512" alt="step 191: 👁 watched, press k on “Search files by meaning”">

192. 👁 watched, 0.3 s after press k on “Search files by meaning”<br>
   <img src="step-192.png" width="512" alt="step 192: 👁 watched, 0.3 s after press k on “Search files by meaning”">

193. 👁 watched, 0.5 s after press k on “Search files by meaning”<br>
   <img src="step-193.png" width="512" alt="step 193: 👁 watched, 0.5 s after press k on “Search files by meaning”">

194. 👁 watched, 0.7 s after press k on “Search files by meaning”<br>
   <img src="step-194.png" width="512" alt="step 194: 👁 watched, 0.7 s after press k on “Search files by meaning”">

195. 👁 watched, 0.9 s after press k on “Search files by meaning”<br>
   <img src="step-195.png" width="512" alt="step 195: 👁 watched, 0.9 s after press k on “Search files by meaning”">

196. 👁 watched, 1.1 s after press k on “Search files by meaning”<br>
   <img src="step-196.png" width="512" alt="step 196: 👁 watched, 1.1 s after press k on “Search files by meaning”">

197. 👁 watched, 1.3 s after press k on “Search files by meaning”<br>
   <img src="step-197.png" width="512" alt="step 197: 👁 watched, 1.3 s after press k on “Search files by meaning”">

198. 👁 watched, 1.5 s after press k on “Search files by meaning”<br>
   <img src="step-198.png" width="512" alt="step 198: 👁 watched, 1.5 s after press k on “Search files by meaning”">

199. 👁 watched, 1.7 s after press k on “Search files by meaning”<br>
   <img src="step-199.png" width="512" alt="step 199: 👁 watched, 1.7 s after press k on “Search files by meaning”">

200. 👁 watched, 1.9 s after press k on “Search files by meaning”<br>
   <img src="step-200.png" width="512" alt="step 200: 👁 watched, 1.9 s after press k on “Search files by meaning”">

201. 👁 watched, 2.1 s after press k on “Search files by meaning”<br>
   <img src="step-201.png" width="512" alt="step 201: 👁 watched, 2.1 s after press k on “Search files by meaning”">

202. after: type “kitchen door” into “Search files by meaning”<br>
   <img src="step-202.png" width="512" alt="step 202: after: type “kitchen door” into “Search files by meaning”">

203. after: press Control+a on “Search files by meaning”<br>
   <img src="step-203.png" width="512" alt="step 203: after: press Control+a on “Search files by meaning”">

204. after: press Backspace on “Search files by meaning”<br>
   <img src="step-204.png" width="512" alt="step 204: after: press Backspace on “Search files by meaning”">

205. after: click “Tap”<br>
   <img src="step-205.png" width="512" alt="step 205: after: click “Tap”">

206. 👁 watched, 0.3 s after type “south fence” into “Search files by meaning”<br>
   <img src="step-206.png" width="512" alt="step 206: 👁 watched, 0.3 s after type “south fence” into “Search files by meaning”">

207. 👁 watched, 0.5 s after type “south fence” into “Search files by meaning”<br>
   <img src="step-207.png" width="512" alt="step 207: 👁 watched, 0.5 s after type “south fence” into “Search files by meaning”">

208. 👁 watched, 0.7 s after type “south fence” into “Search files by meaning”<br>
   <img src="step-208.png" width="512" alt="step 208: 👁 watched, 0.7 s after type “south fence” into “Search files by meaning”">

209. 👁 watched, 0.8 s after type “south fence” into “Search files by meaning”<br>
   <img src="step-209.png" width="512" alt="step 209: 👁 watched, 0.8 s after type “south fence” into “Search files by meaning”">

210. 👁 watched, 1.1 s after type “south fence” into “Search files by meaning”<br>
   <img src="step-210.png" width="512" alt="step 210: 👁 watched, 1.1 s after type “south fence” into “Search files by meaning”">

211. 👁 watched, 1.3 s after type “south fence” into “Search files by meaning”<br>
   <img src="step-211.png" width="512" alt="step 211: 👁 watched, 1.3 s after type “south fence” into “Search files by meaning”">

212. 👁 watched, wait 1.5 s<br>
   <img src="step-212.png" width="512" alt="step 212: 👁 watched, wait 1.5 s">

213. 👁 watched, 0.3 s after wait 1.5 s<br>
   <img src="step-213.png" width="512" alt="step 213: 👁 watched, 0.3 s after wait 1.5 s">

214. 👁 watched, 0.5 s after wait 1.5 s<br>
   <img src="step-214.png" width="512" alt="step 214: 👁 watched, 0.5 s after wait 1.5 s">

215. 👁 watched, 0.7 s after wait 1.5 s<br>
   <img src="step-215.png" width="512" alt="step 215: 👁 watched, 0.7 s after wait 1.5 s">

216. 👁 watched, 0.8 s after wait 1.5 s<br>
   <img src="step-216.png" width="512" alt="step 216: 👁 watched, 0.8 s after wait 1.5 s">

217. 👁 watched, 1.1 s after wait 1.5 s<br>
   <img src="step-217.png" width="512" alt="step 217: 👁 watched, 1.1 s after wait 1.5 s">

218. 👁 watched, 1.3 s after wait 1.5 s<br>
   <img src="step-218.png" width="512" alt="step 218: 👁 watched, 1.3 s after wait 1.5 s">

219. 👁 watched, 1.5 s after wait 1.5 s<br>
   <img src="step-219.png" width="512" alt="step 219: 👁 watched, 1.5 s after wait 1.5 s">

220. 👁 watched, 1.7 s after wait 1.5 s<br>
   <img src="step-220.png" width="512" alt="step 220: 👁 watched, 1.7 s after wait 1.5 s">

221. 👁 watched, 1.9 s after wait 1.5 s<br>
   <img src="step-221.png" width="512" alt="step 221: 👁 watched, 1.9 s after wait 1.5 s">

222. 👁 watched, 2.1 s after wait 1.5 s<br>
   <img src="step-222.png" width="512" alt="step 222: 👁 watched, 2.1 s after wait 1.5 s">

223. 👁 watched, 2.3 s after wait 1.5 s<br>
   <img src="step-223.png" width="512" alt="step 223: 👁 watched, 2.3 s after wait 1.5 s">

224. 👁 watched, 2.5 s after wait 1.5 s<br>
   <img src="step-224.png" width="512" alt="step 224: 👁 watched, 2.5 s after wait 1.5 s">

225. 👁 watched, 2.7 s after wait 1.5 s<br>
   <img src="step-225.png" width="512" alt="step 225: 👁 watched, 2.7 s after wait 1.5 s">

226. 👁 watched, 2.8 s after wait 1.5 s<br>
   <img src="step-226.png" width="512" alt="step 226: 👁 watched, 2.8 s after wait 1.5 s">

227. 👁 watched, 3.1 s after wait 1.5 s<br>
   <img src="step-227.png" width="512" alt="step 227: 👁 watched, 3.1 s after wait 1.5 s">

**The screen it ended on**, after: type “south fence” into “Search files by meaning”

<img src="final.png" width="512" alt="a search on the way from the hint: the final screen">
