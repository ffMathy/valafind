# LauncherKeys · the first result is chosen as the results come

✅ **Holds.** After typing "travel budget", 2 results came and the first row, travel-budget.txt (0.84), is highlighted as chosen while hotel-booking.txt is not; the details pane shows travel-budget.txt, ~/Documents, match 0.84, with its excerpt and preview.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: the first result is chosen as the results come
When the user searches
Then the first result is chosen and the details pane shows it
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”
- typed “Travel budget for the summer trip: flig…” into “Contents”
- typed “Documents/hotel-booking.txt” into “Path in the home folder, such as Docume…”
- typed “Hotel booking confirmation: two nights …” into “Contents”
- typed “travel budget” into “Search files by meaning”
- ~/Documents/travel-budget.txt: a text about the summer trip's travel budget (flights, hotel, food, trains)
- ~/Documents/hotel-booking.txt: a hotel booking confirmation for two nights in Lisbon

**Steps** (16)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/travel-budget.txt” into “Path in the home folder, such as Docume…”">

6. after: type “Travel budget for the summer trip: flig…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “Travel budget for the summer trip: flig…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: type “Documents/hotel-booking.txt” into “Path in the home folder, such as Docume…”<br>
   <img src="step-08.png" width="512" alt="step 8: after: type “Documents/hotel-booking.txt” into “Path in the home folder, such as Docume…”">

9. after: type “Hotel booking confirmation: two nights …” into “Contents”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Hotel booking confirmation: two nights …” into “Contents”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

11. 👁 watched, 0.5 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-11.png" width="512" alt="step 11: 👁 watched, 0.5 s after type “travel budget” into “Search files by meaning”">

12. 👁 watched, 1 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-12.png" width="512" alt="step 12: 👁 watched, 1 s after type “travel budget” into “Search files by meaning”">

13. 👁 watched, 1.5 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-13.png" width="512" alt="step 13: 👁 watched, 1.5 s after type “travel budget” into “Search files by meaning”">

14. 👁 watched, 2 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-14.png" width="512" alt="step 14: 👁 watched, 2 s after type “travel budget” into “Search files by meaning”">

15. 👁 watched, 2.5 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-15.png" width="512" alt="step 15: 👁 watched, 2.5 s after type “travel budget” into “Search files by meaning”">

16. 👁 watched, 3 s after type “travel budget” into “Search files by meaning”<br>
   <img src="step-16.png" width="512" alt="step 16: 👁 watched, 3 s after type “travel budget” into “Search files by meaning”">

**The screen it ended on**, after: type “travel budget” into “Search files by meaning”

<img src="final.png" width="512" alt="the first result is chosen as the results come: the final screen">
