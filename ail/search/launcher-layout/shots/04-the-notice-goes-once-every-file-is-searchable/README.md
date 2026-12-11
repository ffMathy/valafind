# LauncherLayout · the notice goes once every file is searchable

✅ **Holds.** After the box was cleared, indexing finished, and "notes about the workshop" was asked again, the results show with no yellow "Indexing isn’t finished yet…" notice under the header. The footer shows the green tick and "Up to date" on the left. The new ~/Notes2 notes (Today 08:24) are now in the results. The notice had been shown at 88% over this question's results while those notes were being indexed.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the notice goes once every file is searchable
Given a handful of new files (such as 10 notes) are being indexed, and the notice is shown over the results of a
question
When the user clears the question, indexing finishes (while a question stands in the box it holds back), and
the user asks again
Then the notice is gone, and the footer reads "✓ Up to date"
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Notes” into “Folder in the home folder, such as Notes”
- typed “10” into “How many, such as 200”
- typed “notes about the workshop” into “Search files by meaning”
- typed “Notes2” into “Folder in the home folder, such as Notes”
- 10 notes saved in ~/Notes2 (note-1.txt to note-10.txt) with the desktop tool, so they were being indexed during the first search
- 10 notes saved earlier in ~/Notes from a first attempt

**Steps** (62)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: choose “Save many text files” in “Tool to run”<br>
   <img src="step-01.png" width="320" alt="step 1: before: choose “Save many text files” in “Tool to run”">

2. before: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-02.png" width="320" alt="step 2: before: type “Notes” into “Folder in the home folder, such as Notes”">

3. before: type “10” into “How many, such as 200”<br>
   <img src="step-03.png" width="320" alt="step 3: before: type “10” into “How many, such as 200”">

4. before: click “Run tool”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Run tool”">

5. before: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-05.png" width="320" alt="step 5: before: type “notes about the workshop” into “Search files by meaning”">

6. 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”">

7. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

8. 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”">

9. 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-09.png" width="320" alt="step 9: 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”">

10. 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”">

11. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, type “” into “Search files by meaning”">

12. 👁 watched, 1 s after type “” into “Search files by meaning”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 1 s after type “” into “Search files by meaning”">

13. 👁 watched, 2.1 s after type “” into “Search files by meaning”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 2.1 s after type “” into “Search files by meaning”">

14. 👁 watched, 3 s after type “” into “Search files by meaning”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 3 s after type “” into “Search files by meaning”">

15. 👁 watched, 4.1 s after type “” into “Search files by meaning”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 4.1 s after type “” into “Search files by meaning”">

16. 👁 watched, 5.1 s after type “” into “Search files by meaning”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 5.1 s after type “” into “Search files by meaning”">

17. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, press Control+a on “Search files by meaning”">

18. before: press Backspace on “Search files by meaning”<br>
   <img src="step-18.png" width="320" alt="step 18: before: press Backspace on “Search files by meaning”">

19. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

20. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

21. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

22. 👁 watched, 4 s after press Backspace on “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 4 s after press Backspace on “Search files by meaning”">

23. 👁 watched, 5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 5 s after press Backspace on “Search files by meaning”">

24. 👁 watched, wait 5 s<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, wait 5 s">

25. 👁 watched, 2 s after wait 5 s<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 2 s after wait 5 s">

26. 👁 watched, 4 s after wait 5 s<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 4 s after wait 5 s">

27. 👁 watched, 6 s after wait 5 s<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 6 s after wait 5 s">

28. 👁 watched, 8 s after wait 5 s<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 8 s after wait 5 s">

29. 👁 watched, type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, type “notes about the workshop” into “Search files by meaning”">

30. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

31. 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”">

32. 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”">

33. 👁 watched, type “” into “Search files by meaning”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, type “” into “Search files by meaning”">

34. before: type “Notes2” into “Folder in the home folder, such as Notes”<br>
   <img src="step-34.png" width="320" alt="step 34: before: type “Notes2” into “Folder in the home folder, such as Notes”">

35. before: click “Run tool”<br>
   <img src="step-35.png" width="320" alt="step 35: before: click “Run tool”">

36. 👁 watched, 0.5 s after click “Run tool”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, 0.5 s after click “Run tool”">

37. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, 1 s after click “Run tool”">

38. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 1.6 s after click “Run tool”">

39. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, 2 s after click “Run tool”">

40. 👁 watched, 2.5 s after click “Run tool”<br>
   <img src="step-40.png" width="320" alt="step 40: 👁 watched, 2.5 s after click “Run tool”">

41. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-41.png" width="320" alt="step 41: 👁 watched, press Control+a on “Search files by meaning”">

42. before: press Backspace on “Search files by meaning”<br>
   <img src="step-42.png" width="320" alt="step 42: before: press Backspace on “Search files by meaning”">

43. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-43.png" width="320" alt="step 43: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

44. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-44.png" width="320" alt="step 44: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

45. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-45.png" width="320" alt="step 45: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

46. 👁 watched, 4.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-46.png" width="320" alt="step 46: 👁 watched, 4.1 s after press Backspace on “Search files by meaning”">

47. 👁 watched, 5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-47.png" width="320" alt="step 47: 👁 watched, 5 s after press Backspace on “Search files by meaning”">

48. 👁 watched, type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-48.png" width="320" alt="step 48: 👁 watched, type “notes about the workshop” into “Search files by meaning”">

49. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-49.png" width="320" alt="step 49: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

50. 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-50.png" width="320" alt="step 50: 👁 watched, 2.1 s after type “notes about the workshop” into “Search files by meaning”">

51. 👁 watched, press Control+a on “Search files by meaning”<br>
   <img src="step-51.png" width="320" alt="step 51: 👁 watched, press Control+a on “Search files by meaning”">

52. before: press Backspace on “Search files by meaning”<br>
   <img src="step-52.png" width="320" alt="step 52: before: press Backspace on “Search files by meaning”">

53. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-53.png" width="320" alt="step 53: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

54. 👁 watched, 2.1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-54.png" width="320" alt="step 54: 👁 watched, 2.1 s after press Backspace on “Search files by meaning”">

55. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-55.png" width="320" alt="step 55: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

56. 👁 watched, 4 s after press Backspace on “Search files by meaning”<br>
   <img src="step-56.png" width="320" alt="step 56: 👁 watched, 4 s after press Backspace on “Search files by meaning”">

57. 👁 watched, 5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-57.png" width="320" alt="step 57: 👁 watched, 5 s after press Backspace on “Search files by meaning”">

58. 👁 watched, wait 5 s<br>
   <img src="step-58.png" width="320" alt="step 58: 👁 watched, wait 5 s">

59. before: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-59.png" width="320" alt="step 59: before: type “notes about the workshop” into “Search files by meaning”">

60. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-60.png" width="320" alt="step 60: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

61. 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-61.png" width="320" alt="step 61: 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”">

62. 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-62.png" width="320" alt="step 62: 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”">

**The screen it ended on**

<img src="final.png" width="480" alt="the notice goes once every file is searchable: the final screen">
