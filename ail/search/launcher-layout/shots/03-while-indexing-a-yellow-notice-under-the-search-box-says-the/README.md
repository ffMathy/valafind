# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While the video was still indexing, I searched for "zxqv quarterly volcano invoices from 1872" and filtered to PDFs. Right under the header, a pale yellow notice with an amber warning triangle reads "Indexing isn’t finished yet, so results may be incomplete · 50% of your files are searchable". It sits directly above "No matching files". It is the spec's text with the live share filled in: 50% here, matching the index panel's 50% (1 of 2 files), instead of the Given's 41%. Getting exactly 41% would need about 15 more files made through the desktop tools. Earlier, with the launcher open and nothing typed, the hint showed with no yellow notice. During the earlier search on the lease file, the notice showed above the results as well.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while indexing, a yellow notice under the search box says the results may be incomplete
Given indexing is running and 41% of the files are searchable
When the user searches for anything
Then right under the header a yellow notice reads "Indexing isn’t finished yet, so results may be incomplete · 41% of your files are searchable"
And it shows above "No matching files" too, but not with the hint before anything is asked
```

**Test data**

- typed “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”
- typed “Notes on the flat lease: we negotiated …” into “Contents”
- typed “the lease where we negotiated the depos…” into “Search files by meaning”
- chose “Make a video” in “Tool to run”
- typed “Videos/beach-clip.mp4” into “Path in the home folder, such as Videos…”
- typed “a red circle” into “What it shows: a red circle or a blue s…”
- typed “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”
- a text file ~/Documents/lease-notes.txt about the flat lease (indexed quickly)
- a video ~/Videos/beach-clip.mp4 showing a red circle, still indexing, so 1 of 2 files (50%) were searchable during the search

**Steps** (44)

_Each screen is the app just before the agent's action, or what it showed while the agent watched._

1. before: wait 1 s<br>
   <img src="step-01.png" width="320" alt="step 1: before: wait 1 s">

2. before: click “Index Now”<br>
   <img src="step-02.png" width="320" alt="step 2: before: click “Index Now”">

3. 👁 watched, 0.6 s after click “Index Now”<br>
   <img src="step-03.png" width="320" alt="step 3: 👁 watched, 0.6 s after click “Index Now”">

4. 👁 watched, 1.1 s after click “Index Now”<br>
   <img src="step-04.png" width="320" alt="step 4: 👁 watched, 1.1 s after click “Index Now”">

5. 👁 watched, 1.6 s after click “Index Now”<br>
   <img src="step-05.png" width="320" alt="step 5: 👁 watched, 1.6 s after click “Index Now”">

6. 👁 watched, 2.1 s after click “Index Now”<br>
   <img src="step-06.png" width="320" alt="step 6: 👁 watched, 2.1 s after click “Index Now”">

7. 👁 watched, 2.5 s after click “Index Now”<br>
   <img src="step-07.png" width="320" alt="step 7: 👁 watched, 2.5 s after click “Index Now”">

8. 👁 watched, hover over “Up to date”<br>
   <img src="step-08.png" width="320" alt="step 8: 👁 watched, hover over “Up to date”">

9. before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-09.png" width="320" alt="step 9: before: type “Documents/lease-notes.txt” into “Path in the home folder, such as Docume…”">

10. before: type “Notes on the flat lease: we negotiated …” into “Contents”<br>
   <img src="step-10.png" width="320" alt="step 10: before: type “Notes on the flat lease: we negotiated …” into “Contents”">

11. before: click “Run tool”<br>
   <img src="step-11.png" width="320" alt="step 11: before: click “Run tool”">

12. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-12.png" width="320" alt="step 12: 👁 watched, 0.6 s after click “Run tool”">

13. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-13.png" width="320" alt="step 13: 👁 watched, 1.1 s after click “Run tool”">

14. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-14.png" width="320" alt="step 14: 👁 watched, 1.5 s after click “Run tool”">

15. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-15.png" width="320" alt="step 15: 👁 watched, 2.1 s after click “Run tool”">

16. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-16.png" width="320" alt="step 16: 👁 watched, 2.6 s after click “Run tool”">

17. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-17.png" width="320" alt="step 17: 👁 watched, 3.1 s after click “Run tool”">

18. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-18.png" width="320" alt="step 18: 👁 watched, 3.6 s after click “Run tool”">

19. 👁 watched, type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-19.png" width="320" alt="step 19: 👁 watched, type “the lease where we negotiated the depos…” into “Search files by meaning”">

20. 👁 watched, 0.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-20.png" width="320" alt="step 20: 👁 watched, 0.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

21. 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-21.png" width="320" alt="step 21: 👁 watched, 1.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

22. 👁 watched, 1.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-22.png" width="320" alt="step 22: 👁 watched, 1.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

23. 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-23.png" width="320" alt="step 23: 👁 watched, 2.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

24. 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-24.png" width="320" alt="step 24: 👁 watched, 2.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

25. 👁 watched, 3.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-25.png" width="320" alt="step 25: 👁 watched, 3.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

26. 👁 watched, 3.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-26.png" width="320" alt="step 26: 👁 watched, 3.6 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

27. 👁 watched, 4.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”<br>
   <img src="step-27.png" width="320" alt="step 27: 👁 watched, 4.1 s after type “the lease where we negotiated the depos…” into “Search files by meaning”">

28. before: choose “Make a video” in “Tool to run”<br>
   <img src="step-28.png" width="320" alt="step 28: before: choose “Make a video” in “Tool to run”">

29. before: type “Videos/beach-clip.mp4” into “Path in the home folder, such as Videos…”<br>
   <img src="step-29.png" width="320" alt="step 29: before: type “Videos/beach-clip.mp4” into “Path in the home folder, such as Videos…”">

30. before: type “a red circle” into “What it shows: a red circle or a blue s…”<br>
   <img src="step-30.png" width="320" alt="step 30: before: type “a red circle” into “What it shows: a red circle or a blue s…”">

31. before: click “Run tool”<br>
   <img src="step-31.png" width="320" alt="step 31: before: click “Run tool”">

32. 👁 watched, 0.6 s after click “Run tool”<br>
   <img src="step-32.png" width="320" alt="step 32: 👁 watched, 0.6 s after click “Run tool”">

33. 👁 watched, 1.1 s after click “Run tool”<br>
   <img src="step-33.png" width="320" alt="step 33: 👁 watched, 1.1 s after click “Run tool”">

34. 👁 watched, 1.5 s after click “Run tool”<br>
   <img src="step-34.png" width="320" alt="step 34: 👁 watched, 1.5 s after click “Run tool”">

35. 👁 watched, 2.1 s after click “Run tool”<br>
   <img src="step-35.png" width="320" alt="step 35: 👁 watched, 2.1 s after click “Run tool”">

36. 👁 watched, 2.6 s after click “Run tool”<br>
   <img src="step-36.png" width="320" alt="step 36: 👁 watched, 2.6 s after click “Run tool”">

37. 👁 watched, 3.1 s after click “Run tool”<br>
   <img src="step-37.png" width="320" alt="step 37: 👁 watched, 3.1 s after click “Run tool”">

38. 👁 watched, 3.6 s after click “Run tool”<br>
   <img src="step-38.png" width="320" alt="step 38: 👁 watched, 3.6 s after click “Run tool”">

39. 👁 watched, type “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”<br>
   <img src="step-39.png" width="320" alt="step 39: 👁 watched, type “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”">

40. 👁 watched, 1 s after type “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”<br>
   <img src="step-40.png" width="320" alt="step 40: 👁 watched, 1 s after type “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”">

41. 👁 watched, 2.1 s after type “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”<br>
   <img src="step-41.png" width="320" alt="step 41: 👁 watched, 2.1 s after type “zxqv quarterly volcano invoices from 18…” into “Search files by meaning”">

42. 👁 watched, click “PDFs”<br>
   <img src="step-42.png" width="320" alt="step 42: 👁 watched, click “PDFs”">

43. 👁 watched, 1.1 s after click “PDFs”<br>
   <img src="step-43.png" width="320" alt="step 43: 👁 watched, 1.1 s after click “PDFs”">

44. 👁 watched, 2.1 s after click “PDFs”<br>
   <img src="step-44.png" width="320" alt="step 44: 👁 watched, 2.1 s after click “PDFs”">

**The screen it ended on**

<img src="final.png" width="480" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
