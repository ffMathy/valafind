# NameOnly · a video no decoder can read is still found by its name

✅ **Holds.** After searching "sailing trip to Norway", the results show "1 result" and list "sailing-trip-to-norway-k7q3z.mp4" (~/Videos · Today 12:27, match 0.79), with its preview card on the right. The file holds only random bytes, so it was found by its name.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: a video no decoder can read is still found by its name
Given a file "sailing-trip-to-norway-<code>.mp4" of random bytes
When the user searches for "sailing trip to Norway"
Then the file is listed
```

**Test data**

- chose “Save an encoded or binary file” in “Tool to run”
- typed “Videos/sailing-trip-to-norway-k7q3z.mp4” into “Path in the home folder, such as Logs/r…”
- typed “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”
- typed “4096” into “Text (for random bytes: how many, such …”
- typed “sailing trip to Norway” into “Search files by meaning”
- ~/Videos/sailing-trip-to-norway-k7q3z.mp4, made of 4096 random bytes with the desktop tool "Save an encoded or binary file"

**Steps** (24)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save an encoded or binary file” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save an encoded or binary file” in “Tool to run”">

3. after: type “Videos/sailing-trip-to-norway-k7q3z.mp4” into “Path in the home folder, such as Logs/r…”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Videos/sailing-trip-to-norway-k7q3z.mp4” into “Path in the home folder, such as Logs/r…”">

4. after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “random bytes” into “Encoding: utf-16le, utf-16be, utf-16 wi…”">

5. after: type “4096” into “Text (for random bytes: how many, such …”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “4096” into “Text (for random bytes: how many, such …”">

6. after: click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: after: click “Run tool”">

7. 👁 watched, 1.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after type “sailing trip to Norway” into “Search files by meaning”">

8. 👁 watched, 2.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 2.1 s after type “sailing trip to Norway” into “Search files by meaning”">

9. 👁 watched, 3.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 3.1 s after type “sailing trip to Norway” into “Search files by meaning”">

10. 👁 watched, wait 5 s<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, wait 5 s">

11. 👁 watched, 3.1 s after wait 5 s<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.1 s after wait 5 s">

12. 👁 watched, 6.1 s after wait 5 s<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 6.1 s after wait 5 s">

13. 👁 watched, wait 15 s<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, wait 15 s">

14. 👁 watched, 5.1 s after wait 15 s<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 5.1 s after wait 15 s">

15. 👁 watched, wait 20 s<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, wait 20 s">

16. 👁 watched, 5.1 s after wait 20 s<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 5.1 s after wait 20 s">

17. 👁 watched, wait 30 s<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, wait 30 s">

18. 👁 watched, wait 60 s<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, wait 60 s">

19. after: type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-19.png" width="512" alt="step 19: after: type “sailing trip to Norway” into “Search files by meaning”">

20. after: type “” into “Search files by meaning”<br>
   <img src="step-20.png" width="512" alt="step 20: after: type “” into “Search files by meaning”">

21. 👁 watched, 1.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-21.png" width="512" alt="step 21: 👁 watched, 1.1 s after type “sailing trip to Norway” into “Search files by meaning”">

22. 👁 watched, 2.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-22.png" width="512" alt="step 22: 👁 watched, 2.1 s after type “sailing trip to Norway” into “Search files by meaning”">

23. 👁 watched, 3.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-23.png" width="512" alt="step 23: 👁 watched, 3.1 s after type “sailing trip to Norway” into “Search files by meaning”">

24. 👁 watched, 4.1 s after type “sailing trip to Norway” into “Search files by meaning”<br>
   <img src="step-24.png" width="512" alt="step 24: 👁 watched, 4.1 s after type “sailing trip to Norway” into “Search files by meaning”">

**The screen it ended on**, after: type “sailing trip to Norway” into “Search files by meaning”

<img src="final.png" width="512" alt="a video no decoder can read is still found by its name: the final screen">
