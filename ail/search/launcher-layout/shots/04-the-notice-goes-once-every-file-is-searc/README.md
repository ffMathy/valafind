# LauncherLayout · the notice goes once every file is searchable

✅ **Holds.** After the question was cleared, indexing finished and "notes about the workshop" was asked again, the launcher shows "20 results · 3 ms" with files from both ~/Notes and ~/Notes2. The yellow notice, which read 83% searchable earlier, is gone from under the header, and the footer reads "✓ Up to date".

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
- 10 text notes saved in ~/Notes (note-1.txt to note-10.txt), indexed before the first question
- 10 more text notes saved in ~/Notes2 while the question "notes about the workshop" stood in the search box, so the yellow notice showed at 83% searchable

**Steps** (52)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Notes” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Notes” into “Folder in the home folder, such as Notes”">

4. after: type “10” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “10” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”">

7. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

8. 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”">

9. 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”">

10. 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”">

11. 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”">

12. after: type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: after: type “notes about the workshop” into “Search files by meaning”">

13. after: type “Notes2” into “Folder in the home folder, such as Notes”<br>
   <img src="step-13.png" width="512" alt="step 13: after: type “Notes2” into “Folder in the home folder, such as Notes”">

14. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 1 s after click “Run tool”">

15. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2 s after click “Run tool”">

16. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3.1 s after click “Run tool”">

17. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 4 s after click “Run tool”">

18. 👁 watched, 5 s after click “Run tool”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 5 s after click “Run tool”">

19. 👁 watched, 6 s after click “Run tool”<br>
   <img src="step-19.png" width="512" alt="step 19: 👁 watched, 6 s after click “Run tool”">

20. 👁 watched, 7 s after click “Run tool”<br>
   <img src="step-20.png" width="512" alt="step 20: 👁 watched, 7 s after click “Run tool”">

21. 👁 watched, 8 s after click “Run tool”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 8 s after click “Run tool”">

22. after: click “Run tool”<br>
   <img src="step-22.png" width="512" alt="step 22: after: click “Run tool”">

23. 👁 watched, 1.1 s after type “” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 1.1 s after type “” into “Search files by meaning”">

24. 👁 watched, 2 s after type “” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 2 s after type “” into “Search files by meaning”">

25. 👁 watched, 3 s after type “” into “Search files by meaning”<br>
   <img src="step-25.png" width="512" alt="step 25: 👁 watched, 3 s after type “” into “Search files by meaning”">

26. 👁 watched, 4 s after type “” into “Search files by meaning”<br>
   <img src="step-26.png" width="512" alt="step 26: 👁 watched, 4 s after type “” into “Search files by meaning”">

27. 👁 watched, 5 s after type “” into “Search files by meaning”<br>
   <img src="step-27.png" width="512" alt="step 27: 👁 watched, 5 s after type “” into “Search files by meaning”">

28. 👁 watched, 6 s after type “” into “Search files by meaning”<br>
   <img src="step-28.png" width="512" alt="step 28: 👁 watched, 6 s after type “” into “Search files by meaning”">

29. 👁 watched, 7 s after type “” into “Search files by meaning”<br>
   <img src="step-29.png" width="512" alt="step 29: 👁 watched, 7 s after type “” into “Search files by meaning”">

30. 👁 watched, 8 s after type “” into “Search files by meaning”<br>
   <img src="step-30.png" width="512" alt="step 30: 👁 watched, 8 s after type “” into “Search files by meaning”">

31. 👁 watched, 9 s after type “” into “Search files by meaning”<br>
   <img src="step-31.png" width="512" alt="step 31: 👁 watched, 9 s after type “” into “Search files by meaning”">

32. 👁 watched, 10 s after type “” into “Search files by meaning”<br>
   <img src="step-32.png" width="512" alt="step 32: 👁 watched, 10 s after type “” into “Search files by meaning”">

33. after: type “” into “Search files by meaning”<br>
   <img src="step-33.png" width="512" alt="step 33: after: type “” into “Search files by meaning”">

34. after: press Control+a on “Search files by meaning”<br>
   <img src="step-34.png" width="512" alt="step 34: after: press Control+a on “Search files by meaning”">

35. 👁 watched, 1 s after press Backspace on “Search files by meaning”<br>
   <img src="step-35.png" width="512" alt="step 35: 👁 watched, 1 s after press Backspace on “Search files by meaning”">

36. 👁 watched, 2 s after press Backspace on “Search files by meaning”<br>
   <img src="step-36.png" width="512" alt="step 36: 👁 watched, 2 s after press Backspace on “Search files by meaning”">

37. 👁 watched, 3 s after press Backspace on “Search files by meaning”<br>
   <img src="step-37.png" width="512" alt="step 37: 👁 watched, 3 s after press Backspace on “Search files by meaning”">

38. 👁 watched, 4 s after press Backspace on “Search files by meaning”<br>
   <img src="step-38.png" width="512" alt="step 38: 👁 watched, 4 s after press Backspace on “Search files by meaning”">

39. 👁 watched, 5 s after press Backspace on “Search files by meaning”<br>
   <img src="step-39.png" width="512" alt="step 39: 👁 watched, 5 s after press Backspace on “Search files by meaning”">

40. 👁 watched, 6 s after press Backspace on “Search files by meaning”<br>
   <img src="step-40.png" width="512" alt="step 40: 👁 watched, 6 s after press Backspace on “Search files by meaning”">

41. 👁 watched, 7 s after press Backspace on “Search files by meaning”<br>
   <img src="step-41.png" width="512" alt="step 41: 👁 watched, 7 s after press Backspace on “Search files by meaning”">

42. 👁 watched, 8 s after press Backspace on “Search files by meaning”<br>
   <img src="step-42.png" width="512" alt="step 42: 👁 watched, 8 s after press Backspace on “Search files by meaning”">

43. 👁 watched, 9 s after press Backspace on “Search files by meaning”<br>
   <img src="step-43.png" width="512" alt="step 43: 👁 watched, 9 s after press Backspace on “Search files by meaning”">

44. 👁 watched, 10 s after press Backspace on “Search files by meaning”<br>
   <img src="step-44.png" width="512" alt="step 44: 👁 watched, 10 s after press Backspace on “Search files by meaning”">

45. after: press Backspace on “Search files by meaning”<br>
   <img src="step-45.png" width="512" alt="step 45: after: press Backspace on “Search files by meaning”">

46. after: wait 4 s<br>
   <img src="step-46.png" width="512" alt="step 46: after: wait 4 s">

47. 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-47.png" width="512" alt="step 47: 👁 watched, 0.5 s after type “notes about the workshop” into “Search files by meaning”">

48. 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-48.png" width="512" alt="step 48: 👁 watched, 1 s after type “notes about the workshop” into “Search files by meaning”">

49. 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-49.png" width="512" alt="step 49: 👁 watched, 1.5 s after type “notes about the workshop” into “Search files by meaning”">

50. 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-50.png" width="512" alt="step 50: 👁 watched, 2 s after type “notes about the workshop” into “Search files by meaning”">

51. 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-51.png" width="512" alt="step 51: 👁 watched, 2.5 s after type “notes about the workshop” into “Search files by meaning”">

52. 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”<br>
   <img src="step-52.png" width="512" alt="step 52: 👁 watched, 3 s after type “notes about the workshop” into “Search files by meaning”">

**The screen it ended on**, after: type “notes about the workshop” into “Search files by meaning”

<img src="final.png" width="512" alt="the notice goes once every file is searchable: the final screen">
