# DetailsPane · code in the pane

✅ **Holds.** With sort.py chosen, the pane's Preview shows the code in a fixed-width (monospace) font, indented as in the file: 'def sort_items(items):' flush left, 'result = list(items)', 'for i …' and 'return result' at 4 spaces, 'for j …' at 8, 'if result[j] &gt; result[j + 1]:' at 12 and the swap at 16.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def sort_items(items):
    result = lis…” into “Contents”
- typed “python function that sorts a list of it…” into “Search files by meaning”
- a file ~/Documents/sort.py holding an indented Python bubble-sort function sort_items, saved and indexed (footer 'Up to date'), found by searching 'python function that sorts a list of items'

**Steps** (8)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-02.png" width="512" alt="step 2: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

3. after: type “def sort_items(items):
    result = lis…” into “Contents”<br>
   <img src="step-03.png" width="512" alt="step 3: after: type “def sort_items(items):
    result = lis…” into “Contents”">

4. 👁 watched, 1 s after click “Run tool”<br>
   <img src="step-04.png" width="512" alt="step 4: 👁 watched, 1 s after click “Run tool”">

5. 👁 watched, 2 s after click “Run tool”<br>
   <img src="step-05.png" width="512" alt="step 5: 👁 watched, 2 s after click “Run tool”">

6. 👁 watched, 3 s after click “Run tool”<br>
   <img src="step-06.png" width="512" alt="step 6: 👁 watched, 3 s after click “Run tool”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: wait 4 s<br>
   <img src="step-08.png" width="512" alt="step 8: after: wait 4 s">

**The screen it ended on**, after: wait 2 s

<img src="final.png" width="512" alt="code in the pane: the final screen">
