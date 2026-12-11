# LauncherLayout · while indexing, a yellow notice under the search box says the results may be incomplete

✅ **Holds.** While indexing ran (the index panel showed 'Indexing in the background', Phase 2 at 60%), searching showed a pale yellow notice right under the header reading "Indexing isn’t finished yet, so results may be incomplete · 60% of your files are searchable". The percent matched the share at that moment and had risen from earlier screens. The notice sat above the results, and still sits above "No matching files" now that the Mail chip, which none of the files has, is chosen. The hint shown before anything was typed had no notice.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: while indexing, a yellow notice under the search box says the results may be incomplete
Given indexing is running and some of the files are searchable, such as 41%
When the user searches for anything
Then right under the header a yellow notice reads "Indexing isn’t finished yet, so results may be incomplete · 41% of your files are searchable", with the share searchable at that moment
And it shows above "No matching files" too (a kind chip that none of the files has gives it), but not with the hint before anything is asked
```

**Test data**

- chose “Save many text files” in “Tool to run”
- typed “Bulk” into “Folder in the home folder, such as Notes”
- typed “400” into “How many, such as 200”
- typed “notes about tractor parts” into “Search files by meaning”
- 400 text notes saved in ~/Bulk to start indexing

**Steps** (18)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “Save many text files” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “Save many text files” in “Tool to run”">

3. after: type “Bulk” into “Folder in the home folder, such as Notes”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “Bulk” into “Folder in the home folder, such as Notes”">

4. after: type “400” into “How many, such as 200”<br>
   <img src="step-04.png" width="512" alt="step 4: after: type “400” into “How many, such as 200”">

5. after: click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: after: click “Run tool”">

6. 👁 watched, 0.6 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 0.6 s after type “notes about tractor parts” into “Search files by meaning”">

7. 👁 watched, 1.1 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-07.png" width="512" alt="step 7: 👁 watched, 1.1 s after type “notes about tractor parts” into “Search files by meaning”">

8. 👁 watched, 1.6 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-08.png" width="512" alt="step 8: 👁 watched, 1.6 s after type “notes about tractor parts” into “Search files by meaning”">

9. 👁 watched, 2.1 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-09.png" width="512" alt="step 9: 👁 watched, 2.1 s after type “notes about tractor parts” into “Search files by meaning”">

10. 👁 watched, 2.6 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-10.png" width="512" alt="step 10: 👁 watched, 2.6 s after type “notes about tractor parts” into “Search files by meaning”">

11. 👁 watched, 3.1 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 3.1 s after type “notes about tractor parts” into “Search files by meaning”">

12. 👁 watched, 3.6 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 3.6 s after type “notes about tractor parts” into “Search files by meaning”">

13. 👁 watched, 4.1 s after type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 4.1 s after type “notes about tractor parts” into “Search files by meaning”">

14. after: type “notes about tractor parts” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: after: type “notes about tractor parts” into “Search files by meaning”">

15. 👁 watched, 0.6 s after click “Mail”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 0.6 s after click “Mail”">

16. 👁 watched, 1.1 s after click “Mail”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 1.1 s after click “Mail”">

17. 👁 watched, 1.6 s after click “Mail”<br>
   <img src="step-17.png" width="512" alt="step 17: 👁 watched, 1.6 s after click “Mail”">

18. 👁 watched, 2.1 s after click “Mail”<br>
   <img src="step-18.png" width="512" alt="step 18: 👁 watched, 2.1 s after click “Mail”">

**The screen it ended on**, after: click “Mail”

<img src="final.png" width="512" alt="while indexing, a yellow notice under the search box says the results may be incomplete: the final screen">
