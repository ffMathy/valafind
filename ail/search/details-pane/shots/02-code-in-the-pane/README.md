# DetailsPane · code in the pane

✅ **Holds.** sort.py is the chosen result (highlighted in the list, named in the pane). Its Preview is in a fixed-width font, and the lines are indented as saved: def at 0, the docstring, for i and return at 4, for j at 8, if at 12 and the swap line at 16 spaces. Only lines too long for the pane wrap.

_An agent performed this in the running app: it read the spec, set the scenario up through the app, and judged the screen it ended on. Nobody wrote a test for it._

**The scenario**

```gherkin
Scenario: code in the pane
Given "sort.py" is the chosen result
Then its preview is in a fixed-width font, indented as in the file
```

**Test data**

- chose “List the home folder” in “Tool to run”
- chose “Save a text file” in “Tool to run”
- typed “Documents/sort.py” into “Path in the home folder, such as Docume…”
- typed “def bubble_sort(numbers):
    """Sort a…” into “Contents”
- chose “Show a file of the home folder” in “Tool to run”
- typed “Documents/sort.py” into “Path in the home folder, such as .confi…”
- typed “sort a list of numbers” into “Search files by meaning”
- ~/Documents/sort.py: a bubble_sort function in Python, 295 B, with lines indented by 4, 8, 12 and 16 spaces
- the search "sort a list of numbers", which gives sort.py as the only result

**Steps** (10)

_Each screen is the app after what happened before it: the agent's action, or a moment while the agent watched._

1. at the start<br>
   <img src="step-01.png" width="512" alt="step 1: at the start">

2. after: choose “List the home folder” in “Tool to run”<br>
   <img src="step-02.png" width="512" alt="step 2: after: choose “List the home folder” in “Tool to run”">

3. after: click “Run tool”<br>
   <img src="step-03.png" width="512" alt="step 3: after: click “Run tool”">

4. after: choose “Save a text file” in “Tool to run”<br>
   <img src="step-04.png" width="512" alt="step 4: after: choose “Save a text file” in “Tool to run”">

5. after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”<br>
   <img src="step-05.png" width="512" alt="step 5: after: type “Documents/sort.py” into “Path in the home folder, such as Docume…”">

6. after: type “def bubble_sort(numbers):
    """Sort a…” into “Contents”<br>
   <img src="step-06.png" width="512" alt="step 6: after: type “def bubble_sort(numbers):
    &quot;&quot;&quot;Sort a…” into “Contents”">

7. after: click “Run tool”<br>
   <img src="step-07.png" width="512" alt="step 7: after: click “Run tool”">

8. after: choose “Show a file of the home folder” in “Tool to run”<br>
   <img src="step-08.png" width="512" alt="step 8: after: choose “Show a file of the home folder” in “Tool to run”">

9. after: type “Documents/sort.py” into “Path in the home folder, such as .confi…”<br>
   <img src="step-09.png" width="512" alt="step 9: after: type “Documents/sort.py” into “Path in the home folder, such as .confi…”">

10. after: click “Run tool”<br>
   <img src="step-10.png" width="512" alt="step 10: after: click “Run tool”">

**The screen it ended on**, after: type “sort a list of numbers” into “Search files by meaning”

<img src="final.png" width="512" alt="code in the pane: the final screen">
