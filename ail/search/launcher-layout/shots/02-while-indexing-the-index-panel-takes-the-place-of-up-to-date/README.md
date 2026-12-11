# LauncherLayout · while indexing, the index panel takes the place of "Up to date"

✅ **Holds.** Indexing is running ("Indexing in the background", Phase 2 "0 of 1 · indexing", Video "Indexing now"). The index panel ("Index", phases and stages) shows between the list's hint card and the chips row ("All" … "Images", "Any time"). The footer holds only "↑↓ navigate", "↵ open", "Ctrl+↵ show in Files" and "Tab preview", with no "Up to date".

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while indexing, the index panel takes the place of "Up to date"
Given files are being indexed
Then the index panel shows between the list and the chips, and the footer has no "Up to date"
```

**Test data**

- chose “Copy a sample file” in “Tool to run”
- typed “clip.mp4” into “Sample: speech.wav or speech.mp3 (a wea…”
- typed “Videos/clip.mp4” into “Path in the home folder”
- chose “Make a document” in “Tool to run”
- a sample video copied to ~/Videos/clip.mp4, which started indexing

**Steps** (36)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: click “Main menu”<br>
   <img src="step-01.png" width="320" alt="step 1: before: click “Main menu”">

2. before: click “Index Now”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Index Now”">

3. before: click “Main menu”<br>
   <img src="step-03.png" width="320" alt="step 3: before: click “Main menu”">

4. before: click “Main menu”<br>
   <img src="step-04.png" width="320" alt="step 4: before: click “Main menu”">

5. 👁 watched, 0.6 s after click “Main menu”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 0.6 s after click “Main menu”">

6. 👁 watched, 1.1 s after click “Main menu”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 1.1 s after click “Main menu”">

7. 👁 watched, 1.6 s after click “Main menu”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 1.6 s after click “Main menu”">

8. before: choose “Copy a sample file” in “Tool to run”<br>
   <img src="step-08.png" width="320" alt="step 8: before: choose “Copy a sample file” in “Tool to run”">

9. before: click “Index Now”<br>
   <img src="step-09.png" width="320" alt="step 9: before: click “Index Now”">

10. 👁 watched, 0.6 s after click “Index Now”<br>
   <img src="step-10.png" width="320" alt="step 10: 👁 watched, 0.6 s after click “Index Now”">

11. 👁 watched, 1.1 s after click “Index Now”<br>
   <img src="step-11.png" width="320" alt="step 11: 👁 watched, 1.1 s after click “Index Now”">

12. 👁 watched, 1.6 s after click “Index Now”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 1.6 s after click “Index Now”">

13. 👁 watched, 2.1 s after click “Index Now”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 2.1 s after click “Index Now”">

14. 👁 watched, 2.5 s after click “Index Now”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 2.5 s after click “Index Now”">

15. 👁 watched, 3.1 s after click “Index Now”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 3.1 s after click “Index Now”">

16. 👁 watched, 3.5 s after click “Index Now”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 3.5 s after click “Index Now”">

17. 👁 watched, 4.1 s after click “Index Now”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 4.1 s after click “Index Now”">

18. before: type “clip.mp4” into “Sample: speech.wav or speech.mp3 (a wea…”<br>
   <img src="step-18.png" width="320" alt="step 18: before: type “clip.mp4” into “Sample: speech.wav or speech.mp3 (a wea…”">

19. before: type “Videos/clip.mp4” into “Path in the home folder”<br>
   <img src="step-19.png" width="320" alt="step 19: before: type “Videos/clip.mp4” into “Path in the home folder”">

20. before: click “Run tool”<br>
   <img src="step-20.png" width="320" alt="step 20: before: click “Run tool”">

21. 👁 watched, 0.4 s after click “Run tool”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 0.4 s after click “Run tool”">

22. 👁 watched, 0.7 s after click “Run tool”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 0.7 s after click “Run tool”">

23. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 1 s after click “Run tool”">

24. 👁 watched, 1.2 s after click “Run tool”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 1.2 s after click “Run tool”">

25. 👁 watched, 1.6 s after click “Run tool”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 1.6 s after click “Run tool”">

26. 👁 watched, 1.9 s after click “Run tool”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 1.9 s after click “Run tool”">

27. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 2.1 s after click “Run tool”">

28. 👁 watched, 2.4 s after click “Run tool”<br>
   <img src="step-28.png" width="320" alt="step 28: 👁 watched, 2.4 s after click “Run tool”">

29. 👁 watched, 2.8 s after click “Run tool”<br>
   <img src="step-29.png" width="320" alt="step 29: 👁 watched, 2.8 s after click “Run tool”">

30. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-30.png" width="320" alt="step 30: 👁 watched, 3.1 s after click “Run tool”">

31. 👁 watched, 3.3 s after click “Run tool”<br>
   <img src="step-31.png" width="320" alt="step 31: 👁 watched, 3.3 s after click “Run tool”">

32. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 3.6 s after click “Run tool”">

33. 👁 watched, 4 s after click “Run tool”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 4 s after click “Run tool”">

34. 👁 watched, 4.2 s after click “Run tool”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 4.2 s after click “Run tool”">

35. 👁 watched, 4.5 s after click “Run tool”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 4.5 s after click “Run tool”">

36. 👁 watched, choose “Make a document” in “Tool to run”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, choose “Make a document” in “Tool to run”">

**The screen it ended on**

<img src="final.png" width="480" alt="while indexing, the index panel takes the place of &quot;Up to date&quot;: the final screen">
